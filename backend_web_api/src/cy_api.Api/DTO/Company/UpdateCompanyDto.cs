using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.Company;

/* PUT/PATCH /api/companies/{id}
 * DTO for updating Company properties
 * 
 * AUTHORIZATION:
 * - NewbringerAdmin ONLY
 * 
 * UPDATABLE FIELDS:
 * - Name (organization/tenant name)
 * - Email (contact email)
 * 
 * NON-UPDATABLE:
 * - Id (immutable)
 */
public record UpdateCompanyDto(
    Guid Id,
    
    [MinLength(2, ErrorMessage = "Company name must be at least 2 characters")]
    [MaxLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
    string Name,

    [EmailAddress(ErrorMessage = "Invalid email format")]
    string ContactEmail
);
