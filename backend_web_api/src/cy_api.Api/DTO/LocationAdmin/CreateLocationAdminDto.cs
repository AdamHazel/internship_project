using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.LocationAdmin;

/* INVITATION FLOW: \o/
 * 1. Create user in Auth0 (no password)
 * 2. Create LocationAdmin in database
 * 3. Auth0 sends invitation email
 * 4. Admin sets password via Auth0 link
 * 
 * FirstName + LastName = FullName (Auth0 username)
 */
public record CreateLocationAdminDto(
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
    string Email,
    
    [Required(ErrorMessage = "Location ID is required")]
    Guid LocationId
);
