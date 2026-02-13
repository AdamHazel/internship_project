using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.Location;

/*
 * PUT/PATCH /api/locations/{id}
 * DTO for updating Location properties
 * 
 * UPDATABLE FIELDS:
 * - Name
 * - Address fields (Address, City, PostalCode, Country)
 * - IsActive (soft delete / reactivate)
 * 
 * NON-UPDATABLE:
 * - Id (immutable)
 * - CompanyId (fixed at creation)
 */
public record UpdateLocationDto(
    [MinLength(2, ErrorMessage = "Location name must be at least 2 characters")]
    [MaxLength(100, ErrorMessage = "Location name cannot exceed 100 characters")]
    string? Name,

    [MaxLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
    string? Address,

    [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    string? City,

    [MinLength(2, ErrorMessage = "Postal code must be at least 5 characters")]
    [MaxLength(12, ErrorMessage = "Postal code cannot exceed 12 characters")]
    string? PostalCode,

    [MaxLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
    string? Country,
    
    bool? IsActive
);
