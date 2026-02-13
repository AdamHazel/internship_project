namespace cy_api.Api.DTO.LocationOperator;


/* GET method
 * This is used for fetching a single LocationOperator's details
 */
public record LocationOperatorDetailsDto(
    Guid Id,                        // Our internal database ID (NOT the Auth0 user ID)
    string Email,                   // Operator's email from Auth0
    bool EmailVerified,             // Whether email is verified in Auth0
    string? OrganizationName,       // Organization name (null if not assigned)
    string? Location,               // Physical location (null if not specified)
    bool IsActive,                  // Account status (false = deactivated/soft deleted)
    DateTime CreatedAt,             // When operator was created
    DateTime UpdatedAt,             // Last update timestamp
    DateTime? LastLogin             // Last login timestamp from Auth0 (null = never logged in (i think))
);