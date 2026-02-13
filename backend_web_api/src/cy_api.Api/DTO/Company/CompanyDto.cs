namespace cy_api.Api.DTO.Company;

/* GET /api/companies/{id}
 * Response DTO for Company
 * 
 * CONTAINS:
 * - Company details (Name, Email)
 * - Statistics (admin count, location count)
 * - Related data from navigation properties
 */
public record CompanyDto(
    Guid Id,
    string Name,
    string Email,
    int AdminCount,
    int LocationCount,
    int TotalOperators
);
