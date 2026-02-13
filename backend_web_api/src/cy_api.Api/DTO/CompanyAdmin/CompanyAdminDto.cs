namespace cy_api.Api.DTO.CompanyAdmin;

/* GET /api/company-admins/{id}, where id comes from the database(Guid Id)
 * FullName from Auth0 username
 * OrganizationName from Company.Name
 */
public record CompanyAdminDto(
    Guid Id,
    string ExternalId,
    string FullName,
    string Email,
    bool EmailVerified,
    bool IsActive,
    Guid? CompanyId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    DateTime? LastLogin,
    string? OrganizationName
);