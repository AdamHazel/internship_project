namespace cy_api.Api.DTO.RegisteredUser;

/*
 * Complete RegisteredUser information returned from the API
 * Used for GET /api/users/{id} endpoints
 * Combines data from our database and Auth0
 */
public record RegisteredUserDto(
    Guid Id,                        // Our internal database ID (NOT the Auth0 user ID)
    string Email,                   // User's email from Auth0
    bool EmailVerified,             // Whether email is verified in Auth0
    string Name,                    // User's display name
    bool IsActive,                  // Account status (false = deactivated/soft delete)
    DateTime CreatedAt,             // When user was created in Auth0 (UTC)
    DateTime UpdatedAt,             // Last update timestamp from Auth0 (UTC)
    DateTime? LastLogin             // Last login timestamp from Auth0 (null = never logged in)
);