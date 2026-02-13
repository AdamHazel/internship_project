namespace cy_api.Api.DTO.LocationOperator;

/* GET method
 * DTO for returning LocationOperator information
 * This represents the full operator data that gets sent to clients
 * Used in listing <LocationOperators>
 */
public record LocationOperatorListDto(
    Guid Id,
    string Email,
    bool EmailVerified,
    string? OrganizationName,
    string? Location,
    bool IsActive
);