namespace cy_api.Api.DTO.LocationAdmin;

/* GET /api/location-admins/{id}, where id comes from the database(Guid Id)
 * FullName from Auth0 username
 * LocationName from Location.Name
 */
public record LocationAdminDto(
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
