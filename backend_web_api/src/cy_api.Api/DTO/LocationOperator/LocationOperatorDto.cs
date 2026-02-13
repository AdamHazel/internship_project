namespace cy_api.Api.DTO.LocationOperator;

/* FullName from Auth0 username
 * LocationName from Location.Name
 */
public record LocationOperatorDto(
    Guid Id,
    string ExternalId,
    string FullName,
    string Email,
    bool EmailVerified,
    bool IsActive,
    Guid? LocationId,
    Guid? CompanyId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    DateTime? LastLogin,
    string? LocationName,
    string? CompanyName
);