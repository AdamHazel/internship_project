using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.CompanyAdmin;

/* Update DTO for CompanyAdmin
 * Can update: FirstName, LastName, Email, IsActive
 * Cannot update: CompanyId (fixed at creation) */
public record UpdateCompanyAdminDto(
    [MinLength(1, ErrorMessage = "First name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    string? FirstName,
    
    [MinLength(1, ErrorMessage = "Last name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    string? LastName,
    
    [EmailAddress(ErrorMessage = "Invalid email format")]
    string? Email,
    
    bool? IsActive
);
