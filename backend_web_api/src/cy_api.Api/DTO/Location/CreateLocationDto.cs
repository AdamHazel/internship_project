using System.ComponentModel.DataAnnotations;

namespace cy_api.Api.DTO.Location;

/*
 * Payload for POST /api/locations.
 *
 * oO|\Rulez/|Oo
 * - Caller must be allowed to manage the given CompanyId
 *   (f.ex. CompanyAdmin or LocationAdmin for that company).
 * - A Location always belongs to exactly one company (CompanyId).
 * - LocationAdminIds must contain at least one admin, and all admins
 *   must belong to the same company as CompanyId.
 *
 * Persistence, default flags (f.ex. IsActive) and linking to entities
 * are handled in the application layer, not in this DTO.
 */
public record CreateLocationDto(
    [Required(ErrorMessage = "Location name is required")]
    [MinLength(2, ErrorMessage = "Location name must be at least 2 characters")]
    [MaxLength(100, ErrorMessage = "Location name cannot exceed 100 characters")]
    string Name,

    [Required(ErrorMessage = "Address is required")]
    [MaxLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
    string Address,

    [Required(ErrorMessage = "City is required")]
    [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters")]
    string City,

    // In USA they can use up to 10 digits for their zipCode └[◎_◎]┘
    // Noen bittesmå land har ikke postnummer, men ofte minst 3 tegn
    [MinLength(2, ErrorMessage = "Postal code must be at least 2 characters")]
    [MaxLength(12, ErrorMessage = "Postal code cannot exceed 12 characters")]
    string? PostalCode,

    [Required(ErrorMessage = "Country is required")]
    [MaxLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
    string Country,
    
    [Required(ErrorMessage = "Company ID is required")]
    Guid CompanyId,
    
    [Required(ErrorMessage = "At least one Location Admin is required")]
    [MinLength(1, ErrorMessage = "Location must have at least one admin")]
    List<Guid> LocationAdminIds
);
