using System.Net;
using System.Net.Http.Headers;
using Auth0.ManagementApi;
using Auth0.ManagementApi.Models;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Infrastructure.Options;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using cy_api.Domain.Records.Users;
using cy_api.Infrastructure.Services.Helpers;
using Microsoft.Extensions.Logging;

namespace cy_api.Infrastructure.Services.Auth0;

/*
 * Service for talking to Auth0 Management API
 * Creates, reads, updates, and deletes users in Auth0
 * Uses Machine-to-Machine authentication with cached access tokens
 */
public class Auth0ManagementService : IAuth0ManagementService, IDisposable
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly Auth0ManagementSettings _settings;
    private readonly ILogger<Auth0ManagementService> _logger;
    
    /*
     *  --xX SemaphoreSlim Xx--
     * Ensures thread-safe token caching! 
     * It prevents race conditions when multiple requests arrive simultaneously
     * Only one thread can request a new token at a time (Mutex-like)
     * More efficient than lock{} for async or await scenarios
     * https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim?view=net-9.0
     */
    private readonly SemaphoreSlim _tokenLock = new(1, 1);
    private string? _cachedAccessToken;
    private DateTime _tokenExpiry = DateTime.MinValue;

    public Auth0ManagementService(
        IHttpClientFactory httpClientFactory,
        IOptions<Auth0ManagementSettings> settings,
        ILogger<Auth0ManagementService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _settings = settings.Value;
        _logger = logger;
    }

    /*
     * Gets or refreshes Machine-to-Machine access token for Auth0 Management API
     * Token is cached and reused until 5 minutes before expiry
     * Thread-safe using SemaphoreSlim (double-check locking pattern)
     */
    private async Task<string> GetAccessTokenAsync()
    {
        // Return cached token if still valid
        if (_cachedAccessToken != null && DateTime.UtcNow < _tokenExpiry)
        {
            return _cachedAccessToken;
        }

        // Lock to prevent multiple threads from requesting token simultaneously
        await _tokenLock.WaitAsync();
        try
        {
            // Another thread might have refreshed token while we waited
            if (_cachedAccessToken != null && DateTime.UtcNow < _tokenExpiry)
            {
                return _cachedAccessToken;
            }

            var client = _httpClientFactory.CreateClient();
            
            var tokenRequest = new
            {
                client_id = _settings.ClientId,
                client_secret = _settings.ClientSecret,
                audience = _settings.Audience,
                grant_type = "client_credentials"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(tokenRequest),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                $"https://{_settings.Domain}/oauth/token",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to get Auth0 access token: {Error}", error);
                throw new HttpRequestException($"Auth0 token request failed: {response.StatusCode}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<JsonElement>(responseBody);

            _cachedAccessToken = tokenResponse.GetProperty("access_token").GetString()
                ?? throw new InvalidOperationException("Failed to get access token from Auth0");

            var expiresIn = tokenResponse.GetProperty("expires_in").GetInt32();
            _tokenExpiry = DateTime.UtcNow.AddSeconds(expiresIn - 300); // Refresh 5 min before expiry

            _logger.LogInformation("Successfully obtained Auth0 Management API token");
            return _cachedAccessToken;
        }
        finally
        {
            // Always release lock (even if exception occurs)
            _tokenLock.Release();
        }
    }
    
    private async Task<bool> TryAssignRolesToUserByNameAsync(
    HttpClient client,
    string userId,
    IEnumerable<string> roleNames,
    CancellationToken ct = default)
    {
        // Normalize inputs
        var requested = roleNames?
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? new List<string>();

        if (requested.Count == 0)
        {
            _logger.LogInformation("Auth0: No roles requested for user {UserId}", userId);
            return true;
        }

        // 1) Resolve role IDs
        var roleIds = new List<string>();

        foreach (var roleName in requested)
        {
            // IMPORTANT: Auth0 paging is typically 1-based. Use page=1.
            var url =
                $"https://{_settings.Domain}/api/v2/roles?name_filter={Uri.EscapeDataString(roleName)}&per_page=50&page=0";
            ;
            

            _logger.LogInformation("Auth0: Looking up role ID for role name: {RoleName}", roleName);

            HttpResponseMessage resp;
            try
            {
                resp = await client.GetAsync(url, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Auth0: HTTP error calling roles endpoint for role {RoleName}", roleName);
                continue; // best-effort
            }

            if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                var body = await resp.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("Auth0: Missing permission to read roles. Status={Status}. Body={Body}",
                    resp.StatusCode, body);
                return false;
            }

            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync(ct);
                _logger.LogError("Auth0: Role lookup failed for {RoleName}. Status={Status}. Body={Err}",
                    roleName, resp.StatusCode, err);
                return false;
            }

            var json = await resp.Content.ReadAsStringAsync(ct);
            var rolesJson = JsonSerializer.Deserialize<JsonElement>(json);
            _logger.LogInformation(
                "Auth0: roles lookup returned {Count} items for filter {RoleName}",
                rolesJson.GetArrayLength(),
                roleName);

            // name_filter can return partial matches; pick exact match (case-insensitive is usually safer)
            string? matchedId = null;
            foreach (var r in rolesJson.EnumerateArray())
            {
                var name = r.TryGetProperty("name", out var n) ? n.GetString() : null;
                var id = r.TryGetProperty("id", out var i) ? i.GetString() : null;

                if (!string.IsNullOrWhiteSpace(name) &&
                    !string.IsNullOrWhiteSpace(id) &&
                    string.Equals(name.Trim(), roleName, StringComparison.OrdinalIgnoreCase))
                {
                    matchedId = id;
                    break;
                }
            }

            if (matchedId == null)
            {
                _logger.LogWarning("Auth0: No EXACT role match found for role name: {RoleName}", roleName);
                continue;
            }

            roleIds.Add(matchedId);
            _logger.LogInformation("Auth0: Matched role name {RoleName} -> id {RoleId}", roleName, matchedId);
        }

        roleIds = roleIds.Distinct().ToList();

        if (roleIds.Count == 0)
        {
            _logger.LogWarning("Auth0: No role IDs resolved for user {UserId}. Roles NOT assigned. Requested={Roles}",
                userId, string.Join(", ", requested));
            return true; // best-effort: user created, roles skipped
        }

        // 2) Assign role IDs
        var assignUrl = $"https://{_settings.Domain}/api/v2/users/{Uri.EscapeDataString(userId)}/roles";
        var payload = new { roles = roleIds };

        _logger.LogInformation("Auth0: Assigning roles to user {UserId}. roleIds={RoleIds}",
            userId, string.Join(", ", roleIds));

        using var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        HttpResponseMessage assignResp;
        try
        {
            assignResp = await client.PostAsync(assignUrl, content, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Auth0: HTTP error assigning roles to user {UserId}", userId);
            return false;
        }

        if (assignResp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            var err = await assignResp.Content.ReadAsStringAsync(ct);
            _logger.LogWarning("Auth0: Missing permission to assign roles. Status={Status}. Body={Err}",
                assignResp.StatusCode, err);
            return false;
        }

        if (!assignResp.IsSuccessStatusCode)
        {
            var err = await assignResp.Content.ReadAsStringAsync(ct);
            _logger.LogError("Auth0: Role assignment failed for user {UserId}. Status={Status}. Body={Err}",
                userId, assignResp.StatusCode, err);
            return false;
        }

        _logger.LogInformation("Auth0: Role assignment succeeded for user {UserId}", userId);
        return true;
    } 
    
    private async Task<bool> TryRemoveRolesFromUserByNameAsync(
    HttpClient client,
    string userId,
    IEnumerable<string> roleNames,
    CancellationToken ct = default)
{
    // Normalize inputs
    var requested = roleNames?
        .Where(r => !string.IsNullOrWhiteSpace(r))
        .Select(r => r.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList() ?? new List<string>();

    if (requested.Count == 0)
    {
        _logger.LogInformation("Auth0: No roles requested to remove for user {UserId}", userId);
        return true;
    }

    // 1) Resolve role IDs (same logic as assign)
    var roleIds = new List<string>();

    foreach (var roleName in requested)
    {
        var url =
            $"https://{_settings.Domain}/api/v2/roles?name_filter={Uri.EscapeDataString(roleName)}&per_page=50&page=0";

        _logger.LogInformation("Auth0: Looking up role ID for role name (remove): {RoleName}", roleName);

        HttpResponseMessage resp;
        try
        {
            resp = await client.GetAsync(url, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Auth0: HTTP error calling roles endpoint for role {RoleName}", roleName);
            continue; // best-effort
        }

        if (resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogWarning("Auth0: Missing permission to read roles. Status={Status}. Body={Body}",
                resp.StatusCode, body);
            return false;
        }

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("Auth0: Role lookup failed for {RoleName}. Status={Status}. Body={Err}",
                roleName, resp.StatusCode, err);
            return false;
        }

        var json = await resp.Content.ReadAsStringAsync(ct);
        var rolesJson = JsonSerializer.Deserialize<JsonElement>(json);

        string? matchedId = null;
        foreach (var r in rolesJson.EnumerateArray())
        {
            var name = r.TryGetProperty("name", out var n) ? n.GetString() : null;
            var id = r.TryGetProperty("id", out var i) ? i.GetString() : null;

            if (!string.IsNullOrWhiteSpace(name) &&
                !string.IsNullOrWhiteSpace(id) &&
                string.Equals(name.Trim(), roleName, StringComparison.OrdinalIgnoreCase))
            {
                matchedId = id;
                break;
            }
        }

        if (matchedId == null)
        {
            _logger.LogWarning("Auth0: No EXACT role match found for role name (remove): {RoleName}", roleName);
            continue;
        }

        roleIds.Add(matchedId);
        _logger.LogInformation("Auth0: Matched role name (remove) {RoleName} -> id {RoleId}", roleName, matchedId);
    }

    roleIds = roleIds.Distinct().ToList();

    if (roleIds.Count == 0)
    {
        _logger.LogWarning("Auth0: No role IDs resolved for user {UserId}. Roles NOT removed. Requested={Roles}",
            userId, string.Join(", ", requested));
        return true; // best-effort: nothing to remove
    }

    // 2) Remove role IDs
    var removeUrl = $"https://{_settings.Domain}/api/v2/users/{Uri.EscapeDataString(userId)}/roles";
    var payload = new { roles = roleIds };

    _logger.LogInformation("Auth0: Removing roles from user {UserId}. roleIds={RoleIds}",
        userId, string.Join(", ", roleIds));

    using var req = new HttpRequestMessage(HttpMethod.Delete, removeUrl)
    {
        Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json")
    };

    HttpResponseMessage removeResp;
    try
    {
        removeResp = await client.SendAsync(req, ct);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Auth0: HTTP error removing roles from user {UserId}", userId);
        return false;
    }

    if (removeResp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
    {
        var err = await removeResp.Content.ReadAsStringAsync(ct);
        _logger.LogWarning("Auth0: Missing permission to remove roles. Status={Status}. Body={Err}",
            removeResp.StatusCode, err);
        return false;
    }

    if (!removeResp.IsSuccessStatusCode)
    {
        var err = await removeResp.Content.ReadAsStringAsync(ct);
        _logger.LogError("Auth0: Role removal failed for user {UserId}. Status={Status}. Body={Err}",
            userId, removeResp.StatusCode, err);
        return false;
    }

    _logger.LogInformation("Auth0: Role removal succeeded for user {UserId}", userId);
    return true;
}


    /*
     * Creates a new user in Auth0
     * 
     * RECOMMENDED FLOW (password = null):
     * 1. Call this method without password
     * 2. User is created in Auth0 in "pending" state
     * 3. Call CreatePasswordChangeTicketAsync() to send invitation email
     * 4. User sets their own password via secure Auth0 link
     * 
     * LEGACY FLOW (password provided):
     * User is created with initial password (NOT RECOMMENDED for security)
     * 
     * @param email - User's email address (must be unique in Auth0)
     * @param password - Optional initial password (use null for invitation flow)
     * @param username - Display name for the user
     * @param roles - Array of role strings (e.g., ["arcade:CompanyAdmin"])
     * 
     * @returns Auth0 user_id (format: "auth0|abc123")
     */
   public async Task<string> CreateUserAsync(
    string email,
    string name,
    string? password,
    string[] roles)
    {
        _logger.LogInformation("Auth0: CreateUserAsync started for {Email}", email);

        var token = await GetAccessTokenAsync();

        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Keep your current behavior (Auth0 DB connection requires password)
        if (string.IsNullOrWhiteSpace(password))
        {
            password = PasswordUtil.GenerateStrongPassword();
            _logger.LogInformation("Auth0: No password provided; generated temporary password for {Email}", email);
        }

        var createRequest = new Dictionary<string, object>
        {
            ["email"] = email,
            ["name"] = name,
            ["connection"] = "Username-Password-Authentication",
            ["email_verified"] = false,
            ["password"] = password
        };

        using var content = new StringContent(
            JsonSerializer.Serialize(createRequest),
            Encoding.UTF8,
            "application/json");

        _logger.LogInformation("Auth0: Creating user via Management API /api/v2/users");

        var response = await client.PostAsync($"https://{_settings.Domain}/api/v2/users", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Auth0: Failed to create user. Status={Status}. Body={Error}",
                response.StatusCode, error);
            throw new HttpRequestException($"Auth0 user creation failed: {response.StatusCode}");
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        var userResponse = JsonSerializer.Deserialize<JsonElement>(responseBody);

        var userId = userResponse.GetProperty("user_id").GetString()
            ?? throw new InvalidOperationException("Auth0 did not return user_id");

        _logger.LogInformation("Auth0: User created successfully. user_id={UserId}", userId);

        // Best-effort role assignment (doesn't break user creation)
        var ok = await TryAssignRolesToUserByNameAsync(client, userId, roles);
        if (!ok)
        {
            _logger.LogWarning("Auth0: User {UserId} created but role assignment was not completed.", userId);
        }

        return userId;
    }

    // Assigns Auth0 roles to a user by ROLE NAMES (e.g. ["arcade:CompanyAdmin"])
    public async Task<bool> AssignRolesToUserAsync(string auth0UserId, string[] roleNames, CancellationToken ct = default)
    {
        try
        {
            var token = await GetAccessTokenAsync();

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var ok = await TryAssignRolesToUserByNameAsync(
                client, auth0UserId, roleNames, ct);

            if (!ok)
            {
                _logger.LogWarning(
                    "Auth0 role assignment was not completed for user {UserId}",
                    auth0UserId);

                return false;
            }

            _logger.LogInformation(
                "Successfully assigned roles to user {UserId}",
                auth0UserId);

            return true;
        }
        catch (OperationCanceledException)
        {
            // Preserve cancellation semantics
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to assign roles to user {UserId}",
                auth0UserId);

            return false;
        }
    }

    // Assigns Auth0 roles to a user by role IDs
    public async Task AssignRoleIdsToUserAsync(string auth0UserId, string[] roleIds)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var assignRequest = new
        {
            roles = roleIds
        };

        var content = new StringContent(
            JsonSerializer.Serialize(assignRequest),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            $"https://{_settings.Domain}/api/v2/users/{Uri.EscapeDataString(auth0UserId)}/roles",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to assign roles in Auth0: {Error}", error);
            throw new HttpRequestException($"Auth0 role assignment failed: {response.StatusCode}");
        }

        _logger.LogInformation("Successfully assigned roles to user {UserId}", auth0UserId);
    }


     // Gets user information from Auth0 by their user_id
     // Returns email and other user details
    public async Task<Auth0UserInfo?> GetUserAsync(string auth0UserId)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync(
            $"https://{_settings.Domain}/api/v2/users/{Uri.EscapeDataString(auth0UserId)}");

        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("User not found in Auth0: {UserId}", auth0UserId);
                return null;
            }
            
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to get user from Auth0: {Error}", error);
            throw new HttpRequestException($"Auth0 get user failed: {response.StatusCode}");
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        var userResponse = JsonSerializer.Deserialize<JsonElement>(responseBody);

        var email = userResponse.GetProperty("email").GetString() ?? "";
        var emailVerified = userResponse.TryGetProperty("email_verified", out var verifiedProp) 
            && verifiedProp.GetBoolean();
        
        // Extract name from Auth0 (stored as username when user was created)
        var name = userResponse.TryGetProperty("name", out var nameProp) 
            ? nameProp.GetString() ?? email 
            : email;
        
        _logger.LogDebug("Auth0 user {UserId}: email_verified = {EmailVerified}", auth0UserId, emailVerified);
        
        // Parse created_at from Auth0
        DateTime? createdAt = null;
        if (userResponse.TryGetProperty("created_at", out var createdProp) 
            && createdProp.ValueKind == JsonValueKind.String)
        {
            var createdStr = createdProp.GetString();
            if (!string.IsNullOrWhiteSpace(createdStr) && DateTime.TryParse(createdStr, out var parsed))
            {
                createdAt = parsed;
            }
        }
        
        // Parse updated_at from Auth0
        DateTime? updatedAt = null;
        if (userResponse.TryGetProperty("updated_at", out var updatedProp) 
            && updatedProp.ValueKind == JsonValueKind.String)
        {
            var updatedStr = updatedProp.GetString();
            if (!string.IsNullOrWhiteSpace(updatedStr) && DateTime.TryParse(updatedStr, out var parsed))
            {
                updatedAt = parsed;
            }
        }
        
        // last_login is null if user never logged in
        DateTime? lastLogin = null;
        if (userResponse.TryGetProperty("last_login", out var lastLoginProp) 
            && lastLoginProp.ValueKind == JsonValueKind.String)
        {
            var lastLoginStr = lastLoginProp.GetString();
            if (!string.IsNullOrWhiteSpace(lastLoginStr) && DateTime.TryParse(lastLoginStr, out var parsed))
            {
                lastLogin = parsed;
            }
        }

        return new Auth0UserInfo(email, emailVerified, name, createdAt, updatedAt, lastLogin);
    }

    // Searches Auth0 users by app_metadata role (set at creation time)
    // Returns minimal summary needed for syncing
    public async Task<List<Auth0UserSummary>> FindUsersByAppMetadataRoleAsync(string role)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var results = new List<Auth0UserSummary>();
        var perPage = 100;
        var page = 0;
        var query = $"app_metadata.roles:\"{role}\"";

        while (true)
        {
            var url =
                $"https://{_settings.Domain}/api/v2/users?q={Uri.EscapeDataString(query)}&search_engine=v3&per_page={perPage}&page={page}&fields=user_id,email,username&include_fields=true";

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to search users in Auth0: {Error}", error);
                throw new HttpRequestException($"Auth0 user search failed: {response.StatusCode}");
            }

            var body = await response.Content.ReadAsStringAsync();
            var arr = JsonSerializer.Deserialize<JsonElement>(body);
            if (arr.ValueKind != JsonValueKind.Array)
            {
                break;
            }

            var batchCount = 0;
            foreach (var u in arr.EnumerateArray())
            {
                var id = u.TryGetProperty("user_id", out var idProp) ? idProp.GetString() : null;
                var email = u.TryGetProperty("email", out var emProp) ? emProp.GetString() : null;
                var username = u.TryGetProperty("username", out var unProp) ? unProp.GetString() : null;
                if (!string.IsNullOrWhiteSpace(id))
                {
                    results.Add(new Auth0UserSummary(id!, email ?? string.Empty, username));
                    batchCount++;
                }
            }

            if (batchCount < perPage)
                break;

            page++;
        }

        return results;
    }

    // Updates a user's username in Auth0
    public async Task UpdateUsernameAsync(string auth0UserId, string newUsername)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var patchBody = new
        {
            username = newUsername
        };

        var content = new StringContent(
            JsonSerializer.Serialize(patchBody),
            Encoding.UTF8,
            "application/json");

        var request = new HttpRequestMessage(new HttpMethod("PATCH"),
            $"https://{_settings.Domain}/api/v2/users/{Uri.EscapeDataString(auth0UserId)}")
        {
            Content = content
        };

        var response = await client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to update username in Auth0 for {UserId}: {Error}", auth0UserId, error);
            throw new HttpRequestException($"Auth0 update username failed: {response.StatusCode}");
        }

        _logger.LogInformation("Successfully updated username in Auth0 for {UserId}", auth0UserId);
    }

    /*
     * Creates a password change/setup ticket in Auth0
     * Used for user invitations - sends email with link to set their password
     * 
     * DOCUMENTATION:
     * https://auth0.com/docs/api/management/v2#!/Tickets/post_password_change
     * 
     * FLOW:
     * 1. Create user in Auth0 WITHOUT password
     * 2. Call this method to generate invitation ticket
     * 3. Auth0 sends email to user with secure link
     * 4. User clicks link and sets their own password
     * 5. User is redirected to resultUrl after completion
     * 
     * BENEFITS:
     * - No passwords transmitted through your API
     * - User sets their own secure password
     * - Email verification handled by Auth0
     * - Secure password reset flow built-in
     * 
     * PARAMETERS:
     * @param auth0UserId - The Auth0 user_id (e.g., "auth0|abc123")
     * @param resultUrl - URL to redirect user after password is set (e.g., "https://portal.arcade.com/login")
     * 
     * RETURNS: URL string that Auth0 will send via email (ticket expires in 5 days)
     */
    public async Task<string> CreatePasswordChangeTicketAsync(string auth0UserId, string resultUrl)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var ticketRequest = new
        {
            user_id = auth0UserId,
            result_url = resultUrl,
            ttl_sec = 432000
        };

        var content = new StringContent(
            JsonSerializer.Serialize(ticketRequest),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            $"https://{_settings.Domain}/api/v2/tickets/password-change",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to create password change ticket: {Error}", error);
            throw new HttpRequestException($"Auth0 password ticket creation failed: {response.StatusCode}");
        }

        var responseBody = await response.Content.ReadAsStringAsync();
        var ticketResponse = JsonSerializer.Deserialize<JsonElement>(responseBody);
        
        var ticketUrl = ticketResponse.GetProperty("ticket").GetString()
            ?? throw new InvalidOperationException("No ticket URL returned from Auth0");

        _logger.LogInformation("Created password change ticket for user {UserId}", auth0UserId);
        return ticketUrl;
    }

    /*
     * Sends email verification to user
     * Used when user needs to verify their email address
     * 
     * DOCUMENTATION:
     * https://auth0.com/docs/api/management/v2#!/Jobs/post_verification_email
     * 
     * @param auth0UserId - The Auth0 user_id to send verification email to
     */
    public async Task SendVerificationEmailAsync(string auth0UserId)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var verifyRequest = new
        {
            user_id = auth0UserId
        };

        var content = new StringContent(
            JsonSerializer.Serialize(verifyRequest),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(
            $"https://{_settings.Domain}/api/v2/jobs/verification-email",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to send verification email: {Error}", error);
            throw new HttpRequestException($"Auth0 verification email failed: {response.StatusCode}");
        }

        _logger.LogInformation("Sent verification email to user {UserId}", auth0UserId);
    }

    // Deletes a user from Auth0 by user_id
    public async Task DeleteUserAsync(string auth0UserId)
    {
        var token = await GetAccessTokenAsync();
        var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.DeleteAsync(
            $"https://{_settings.Domain}/api/v2/users/{Uri.EscapeDataString(auth0UserId)}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to delete user from Auth0: {Error}", error);
            throw new HttpRequestException($"Auth0 user deletion failed: {response.StatusCode}");
        }

        _logger.LogInformation("Successfully deleted user from Auth0: {UserId}", auth0UserId);
    }
    
 
    public async Task<string?> GetUserIdByEmailAsync(string email)
    {
       try
        {
           var token = await GetAccessTokenAsync();

            _logger.LogInformation("Auth0: Access token acquired");

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var requestUrl =
                $"https://{_settings.Domain}/api/v2/users-by-email?email={Uri.EscapeDataString(email)}";

            _logger.LogInformation("Auth0: Sending GET request to {Url}", requestUrl);

            var response = await client.GetAsync(requestUrl);

            _logger.LogInformation(
                "Auth0: Response received. StatusCode = {StatusCode}",
                response.StatusCode);

            // Permission issues → return null
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
                response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                _logger.LogWarning(
                    "Auth0: Permission issue when checking user by email {Email} (StatusCode = {StatusCode})",
                    email, response.StatusCode);
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                _logger.LogError(
                    "Auth0: Non-success status for email {Email}. StatusCode = {StatusCode}. Error = {Error}",
                    email, response.StatusCode, error);

                throw new HttpRequestException(
                    $"Auth0 user lookup failed: {response.StatusCode}");
            }

            _logger.LogInformation("Auth0: Reading response body");

            var responseBody = await response.Content.ReadAsStringAsync();
            var users = JsonSerializer.Deserialize<JsonElement>(responseBody);

            if (users.ValueKind != JsonValueKind.Array)
            {
                _logger.LogWarning(
                    "Auth0: Unexpected JSON format returned for email {Email}",
                    email);
                return null;
            }

            if (users.GetArrayLength() == 0)
            {
                _logger.LogInformation(
                    "Auth0: No user found for email {Email}",
                    email);

                return null;
            }

            _logger.LogInformation(
                "Auth0: {UserCount} user(s) found for email {Email}",
                users.GetArrayLength(), email);


            var user = users[0];

            if (user.TryGetProperty("user_id", out var userIdProp))
            {
                var userId = userIdProp.GetString();

                _logger.LogInformation(
                    "Auth0: User ID extracted for email {Email}: {UserId}",
                    email, userId);

                return userId;
            }

            _logger.LogWarning(
                "Auth0: User found but user_id missing for email {Email}",
                email);

            return null;
        }
        catch (Exception ex)
        {

            Console.WriteLine($"[Auth0] Exception occurred: {ex}");

            return null;
        }
        finally
        {
            _logger.LogInformation(
                "Auth0 lookup completed for email: {Email}",
                email);
        }
    }

    public async Task<bool> RemoveRolesFromUserAsync(
        string auth0UserId,
        string[] roleNames,
        CancellationToken ct = default)
    {
        try
        {
            var token = await GetAccessTokenAsync();

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var ok = await TryRemoveRolesFromUserByNameAsync(client, auth0UserId, roleNames, ct);

            if (!ok)
            {
                _logger.LogWarning("Auth0 role removal was not completed for user {UserId}", auth0UserId);
                return false;
            }

            _logger.LogInformation("Successfully removed roles from user {UserId}", auth0UserId);
            return true;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to remove roles from user {UserId}", auth0UserId);
            return false;
        }
    }


    // Clean up SemaphoreSlim when service is disposed
    public void Dispose()
    {
        _tokenLock?.Dispose();
    }
    
    
}
