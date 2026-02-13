using cy_api.Api.DTO.RegisteredUser;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IRegisteredUsersService _usersService;
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IRegisteredUsersService usersService,
        IAuth0ManagementService auth0Service,
        ILogger<UsersController> logger)
    {
        _usersService = usersService;
        _auth0Service = auth0Service;
        _logger = logger;
    }

    /*
     * POST /api/users/register - Self-registration for new users
     * No authorization required - this is a public endpoint
     * Flow:
     *   1. Create user in Auth0 with arcade:RegisteredUser role
     *   2. Create user record in our database with Auth0 user_id
     *   3. Return created user info
     */
    [HttpPost("register")]
    [Authorize (Roles = "arcade:RegisteredUser")] // This is for testing
    // [AllowAnonymous] // For å teste uten token
    [Tags("User Management")]
    public async Task<ActionResult<RegisteredUserDto>> RegisterUser(CreateRegisteredUserDto dto)
    {
        try
        {
            // Create user in Auth0 (name is used as username since Auth0 doesn't allow email as username)
            var auth0UserId = await _auth0Service.CreateUserAsync(
                dto.Email,
                dto.Name,
                dto.Password, // Use name as username (Auth0 requirement)
                new[] { "arcade:RegisteredUser" }
            );

            // Create user in our database with Auth0 ID
            var user = await _usersService.CreateRegisteredUserAsync(
                auth0UserId,
                dto.Name,
                dto.Email
            );

            var responseDto = new RegisteredUserDto(
                user.Id,
                dto.Email,
                false, // New accounts start unverified
                dto.Name, // Name from input (FirstName + LastName), stored in Auth0 as username
                user.IsActive,
                DateTime.UtcNow, // Timestamps from Auth0
                DateTime.UtcNow,
                null // Newly created user hasn't logged in yet
            );

            return CreatedAtAction(
                nameof(GetUser),
                new { id = user.Id },
                responseDto
            );
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to create user in Auth0");
            return StatusCode(500, "Failed to create user in Auth0. User might already exist.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating user");
            return StatusCode(500, "An unexpected error occurred while creating user");
        }
    }

    /*
     * GET /api/users/{id} - Get single user by ID
     * Requires admin authorization
     */
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "AdminPolicy")]
    [Tags("User Management")]
    public async Task<ActionResult<RegisteredUserDto>> GetUser(Guid id)
    {
        var user = await _usersService.GetRegisteredUserByIdAsync(id);

        if (user == null)
            return NotFound($"User with ID {id} not found");

        // Fetch email and timestamps from Auth0
        var userInfo = await _auth0Service.GetUserAsync(user.ExternalId);
        var email = userInfo?.Email ?? user.Email ?? user.ExternalId;

        var dto = new RegisteredUserDto(
            user.Id,
            email,
            userInfo?.EmailVerified ?? false,
            userInfo?.Name ?? email, // Name from Auth0, fallback to email
            user.IsActive,
            userInfo?.CreatedAt ?? DateTime.UtcNow,
            userInfo?.UpdatedAt ?? DateTime.UtcNow,
            userInfo?.LastLogin
        );

        return Ok(dto);
    }

    /*
     * GET /api/users - List all users
     * Requires admin authorization
     */
    [HttpGet]
    [Authorize(Policy = "AdminPolicy")]
    [Tags("User Management")]
    public async Task<ActionResult<IEnumerable<RegisteredUserDto>>> GetUsers()
    {
        var users = await _usersService.GetAllRegisteredUsersAsync();
        
        // Fetch emails from Auth0 for all users
        var userDtos = new List<RegisteredUserDto>();
        foreach (var user in users)
        {
            var userInfo = await _auth0Service.GetUserAsync(user.ExternalId);
            var email = userInfo?.Email ?? user.Email ?? user.ExternalId;
            
            userDtos.Add(new RegisteredUserDto(
                user.Id,
                email,
                userInfo?.EmailVerified ?? false,
                userInfo?.Name ?? email, // Name from Auth0, fallback to email
                user.IsActive,
                userInfo?.CreatedAt ?? DateTime.UtcNow,
                userInfo?.UpdatedAt ?? DateTime.UtcNow,
                userInfo?.LastLogin
            ));
        }

        return Ok(userDtos);
    }

    /*
     * DELETE /api/users/{id} - Hard delete user
     * Requires admin authorization
     * Deletes from both Auth0 and database
     */
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminPolicy")]
    [Tags("User Management")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var user = await _usersService.GetRegisteredUserByIdAsync(id);

        if (user == null)
            return NotFound($"User with ID {id} not found");

        try
        {
            // Delete from Auth0 first
            await _auth0Service.DeleteUserAsync(user.ExternalId);

            // Then delete from our database
            await _usersService.DeleteRegisteredUserAsync(id);

            _logger.LogInformation("Deleted user {UserId} and Auth0 user {Auth0UserId}",
                id, user.ExternalId);

            return Ok(new { message = "User deleted successfully" });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to delete user from Auth0");
            return StatusCode(500, "Failed to delete user from Auth0");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting user");
            return StatusCode(500, "An unexpected error occurred while deleting user");
        }
    }
}
