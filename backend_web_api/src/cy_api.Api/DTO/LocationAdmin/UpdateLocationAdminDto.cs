using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.LocationAdmin;

/*
 * UPDATABLE:
 * - FirstName, LastName (updates Auth0 username)
 * - Email (triggers Auth0 verification)
 * - IsActive (changes user's active status)
 * - LocationId (changes user's location)
 * 
 * NON-UPDATABLE:
 * - ExternalId (Auth0 user_id)
 * - CompanyId (fixed at creation)
 */
public record UpdateLocationAdminDto(
    [MinLength(1, ErrorMessage = "First name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    string? FirstName,
    
    [MinLength(1, ErrorMessage = "Last name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    string? LastName,
    
    [EmailAddress(ErrorMessage = "Invalid email format")]
    string? Email,
    
    bool? IsActive,
    
    Guid? LocationId
);
