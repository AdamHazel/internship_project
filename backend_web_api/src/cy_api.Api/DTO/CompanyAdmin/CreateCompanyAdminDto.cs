using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.CompanyAdmin;

/* POST /api/companyadmins
 * DTO for creating a new CompanyAdmin
 * 
 * FLOW:
 * 1. Backend creates user in Auth0 without password
 * 2. Backend creates CompanyAdmin record in database
 * 3. Backend generates password-change ticket via Auth0
 * 4. Auth0 sends invitation email to admin with secure link
 * 5. Admin sets their own password via Auth0-hosted page
 * 
 * AUTHORIZATION:
 * - NewbringerAdmin: Can create admins for any company
 * - CompanyAdmin: Can create admins for their own company only
 * 
 * FRONTEND:
 * - CompanyId: Dropdown from GET /api/companies (NewbringerAdmin) or derived from current user (CompanyAdmin)
 * 
 * NOTES:
 * - FullName is combined by FirstName and LastName and used as Auth0 username
 * - OrganizationName comes from Company.Name
 */
public record CreateCompanyAdminDto(
    [Required(ErrorMessage = "Company ID is required")]
    Guid CompanyId,
    
    [Required(ErrorMessage = "First name is required")]
    [MinLength(1, ErrorMessage = "First name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    string FirstName,
    
    [Required(ErrorMessage = "Last name is required")]
    [MinLength(1, ErrorMessage = "Last name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    string LastName,

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    string Email // Admins's email address for Auth0 login
);