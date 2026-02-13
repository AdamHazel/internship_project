using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.RegisteredUser;

/* DTO for creating a new RegisteredUser
 * Used for self-registration endpoint (no admin required)
 */
public record CreateRegisteredUserDto
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public required string Email { get; init; }
    
    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Password { get; init; }
    
    [Required(ErrorMessage = "Name is required")]
    [MinLength(2, ErrorMessage = "Name must have at least 2 characters")]
    public required string Name { get; init; }
}
