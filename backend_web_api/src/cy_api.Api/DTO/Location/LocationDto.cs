namespace cy_api.Api.DTO.Location;

/*
 * GET /api/locations/{id}
 * Response DTO for Location
 * 
 * CONTAINS:
 * - All location details (name, full address)
 * - Status (IsActive)
 * - Related data (CompanyId, admin count, operator count)
 */
public record LocationDto(
    Guid Id,
    string Name,
    string Address,
    string City,
    string PostalCode,
    string Country,
    bool IsActive,
    Guid CompanyId,
    string? CompanyName,
    int AdminCount,
    int OperatorCount
);
