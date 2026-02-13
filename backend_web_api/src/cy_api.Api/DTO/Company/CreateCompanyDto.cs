using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.Company;

/* POST /api/companies
 * DTO for creating a new Company (Tenant)
 * 
 * AUTHORIZATION:
 * - NewbringerAdmin ONLY
 * 
 * FLOW:
 * 1. NewbringerAdmin creates company/tenant
 * 2. Backend creates Company record in database
 * 3. CompanyAdmins can then be created for this company
 * 4. Company can have multiple locations and admins
 * 
 * NOTES:
 * - Represents a tenant/organization in multi-tenant architecture
 * - Company.Name is used as "OrganizationName" for admins
 * - Email is contact email for the company
 */
public record CreateCompanyDto(
    [Required(ErrorMessage = "Company name is required")]
    [MinLength(2, ErrorMessage = "Company name must be at least 2 characters")]
    [MaxLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
    string Name,

    [Required(ErrorMessage = "Company email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    string ContactEmail
);
