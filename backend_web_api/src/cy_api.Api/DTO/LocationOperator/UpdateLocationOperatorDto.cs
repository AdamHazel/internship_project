using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.LocationOperator;

/*
 * UPDATABLE:
 * - FirstName, LastName (updates Auth0 username)
 * - Email (triggers Auth0 verification)
 * - LocationId, IsActive
 * 
 * NON-UPDATABLE:
 * - ExternalId (Auth0 user_id is immutable)
 * - CompanyId (fixed at creation)
 */
public record UpdateLocationOperatorDto(
    [MinLength(1, ErrorMessage = "First name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    string? FirstName,

    [MinLength(1, ErrorMessage = "Last name must be at least 1 character")]
    [MaxLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    string? LastName,

    [EmailAddress(ErrorMessage = "Invalid email format")]
    string? Email,

    Guid? LocationId,
    Guid? CompanyId,
    
    bool? IsActive
);
