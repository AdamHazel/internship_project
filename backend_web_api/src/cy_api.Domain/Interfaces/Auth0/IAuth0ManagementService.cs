using cy_api.Domain.Records.Users;

namespace cy_api.Domain.Interfaces.Auth0;

// Interface for Auth0 Management API - talks to Auth0 for user management
public interface IAuth0ManagementService
{
    /// <summary>
    /// Creates a user in auth0 based on email and password. If password is not provided, a temporary password is generated. Roles are also attached (if any are provided)
    /// </summary>
    /// <param name="email">Email of created user</param>
    /// <param name="name">Name of created user</param>
    /// <param name="password">Password connected to account (if null, temporary password generated)</param>
    /// <param name="roles">An array of roles to connect to user</param>
    /// <returns></returns>
    Task<string> CreateUserAsync(string email, string name, string? password,  string[] roles);

    Task<string?> GetUserIdByEmailAsync(string email);
    
    // Gets user info from Auth0 by user_id
    Task<Auth0UserInfo?> GetUserAsync(string auth0UserId);
    
    // Updates username in Auth0
    Task UpdateUsernameAsync(string auth0UserId, string newUsername);
    
    /* Creates password change ticket - Auth0 sends invitation email
     * User clicks link and sets their own password */
    Task<string> CreatePasswordChangeTicketAsync(string auth0UserId, string resultUrl);
    
    // Sends verification email to user
    Task SendVerificationEmailAsync(string auth0UserId);
    
    // Deletes user from Auth0
    Task DeleteUserAsync(string auth0UserId);
    
    // Searches Auth0 users by role
    Task<List<Auth0UserSummary>> FindUsersByAppMetadataRoleAsync(string role);
    
    // Assigns roles to user
    Task AssignRoleIdsToUserAsync(string auth0UserId, string[] roleIds);

    /// <summary>
    /// Tries to add given roles on the principle of best effort. If the role is already attached, then this is considered as a successful operation
    /// </summary>
    /// <param name="auth0UserId">auth0 unique id for user</param>
    /// <param name="roleNames">An array of roles to be removed</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns></returns>
    Task<bool> AssignRolesToUserAsync(string auth0UserId, string[] roleNames, CancellationToken ct = default);

    /// <summary>
    /// Tries to remove given roles on the principle of best effort. If the role does not exist, this is considered as a success
    /// </summary>
    /// <param name="auth0UserId">auth0 unique id for user</param>
    /// <param name="roleNames">An array of roles to be removed</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>True if roles were successfully removed, false otherwise</returns>
    Task<bool> RemoveRolesFromUserAsync(
        string auth0UserId,
        string[] roleNames,
        CancellationToken ct = default);
}


// User summary from Auth0 search
public record Auth0UserSummary(string UserId, string Email, string? Username);
