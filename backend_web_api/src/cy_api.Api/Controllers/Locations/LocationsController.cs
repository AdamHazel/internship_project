using cy_api.Api.DTO.Location;
using cy_api.Domain.Interfaces.Locations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.Locations;

[ApiController]
[Route("api/locations")]
public class LocationsController : ControllerBase
{
    private readonly ILocationsService _locationsService;
    private readonly ILogger<LocationsController> _logger;

    public LocationsController(
        ILocationsService locationsService,
        ILogger<LocationsController> logger)
    {
        _locationsService = locationsService;
        _logger = logger;
    }

    /*
     * POST /api/locations - Create new location
     * CompanyAdmin: creates location for their company
     * LocationAdmin: creates location and is automatically assigned as admin
     * 
     * NOTE: Locations are NOT users - no Auth0 integration
     * Only database operations
     */
    [HttpPost]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Management")]
    public async Task<ActionResult<LocationDto>> CreateLocation(CreateLocationDto dto)
    {
        try
        {
            // Location MUST have at least one admin
            if (dto.LocationAdminIds == null || dto.LocationAdminIds.Count == 0)
            {
                return BadRequest("Location must have at least one admin");
            }

            var location = await _locationsService.CreateLocationAsync(
                dto.Name,
                dto.Address,
                dto.City,
                dto.PostalCode,
                dto.Country,
                dto.CompanyId,
                dto.LocationAdminIds
            );

            _logger.LogInformation(
                "Created Location {LocationId} with {AdminCount} admin(s)", 
                location.Id,
                dto.LocationAdminIds.Count
            );

            var locationWithDetails = await _locationsService.GetLocationByIdAsync(location.Id);

            var responseDto = new LocationDto(
                locationWithDetails!.Id,
                locationWithDetails.Name,
                locationWithDetails.Address,
                locationWithDetails.City,
                locationWithDetails.PostalCode,
                locationWithDetails.Country,
                locationWithDetails.IsActive,
                locationWithDetails.CompanyId,
                locationWithDetails.Company?.Name,
                locationWithDetails.LocationAdmins?.Count ?? 0,
                locationWithDetails.LocationOperators?.Count ?? 0
            );

            return CreatedAtAction(nameof(GetLocation), new { id = location.Id }, responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Company not found for Location creation");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating Location");
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /*
     * GET /api/locations/{id} - Get single location by ID
     */
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Management")]
    public async Task<ActionResult<LocationDto>> GetLocation(Guid id)
    {
        var location = await _locationsService.GetLocationByIdAsync(id);

        if (location == null)
            return NotFound($"Location with ID {id} not found");

        var dto = new LocationDto(
            location.Id,
            location.Name,
            location.Address,
            location.City,
            location.PostalCode,
            location.Country,
            location.IsActive,
            location.CompanyId,
            location.Company?.Name,
            location.LocationAdmins?.Count ?? 0,
            location.LocationOperators?.Count ?? 0
        );

        return Ok(dto);
    }

    /*
     * GET /api/locations - List locations
     * CompanyAdmin: gets all locations in their company
     * LocationAdmin: gets their own locations
     */
    [HttpGet]
    [AllowAnonymous] // makes it possible without a token
    // [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Management")]
    public async Task<ActionResult<IEnumerable<LocationDto>>> GetLocations()
    {
        var locations = await _locationsService.GetAllLocationsAsync();
        
        var locationDtos = locations.Select(location => new LocationDto(
            location.Id,
            location.Name,
            location.Address,
            location.City,
            location.PostalCode,
            location.Country,
            location.IsActive,
            location.CompanyId,
            location.Company?.Name,
            location.LocationAdmins?.Count ?? 0,
            location.LocationOperators?.Count ?? 0
        )).ToList();

        return Ok(locationDtos);
    }

    /*
     * PUT /api/locations/{id} - Update location
     * No Auth0 integration - only database update
     */
    [HttpPut("{id:guid}")]
    [AllowAnonymous] // Makes it possible without a token
    // [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Management")]
    public async Task<ActionResult<LocationDto>> UpdateLocation(Guid id, UpdateLocationDto dto)
    {
        var location = await _locationsService.GetLocationByIdAsync(id);
        if (location == null)
            return NotFound($"Location with ID {id} not found");

        try
        {
            var updatedLocation = await _locationsService.UpdateLocationAsync(
                id,
                dto.Name,
                dto.Address,
                dto.City,
                dto.PostalCode,
                dto.Country,
                dto.IsActive
            );

            var responseDto = new LocationDto(
                updatedLocation.Id,
                updatedLocation.Name,
                updatedLocation.Address,
                updatedLocation.City,
                updatedLocation.PostalCode,
                updatedLocation.Country,
                updatedLocation.IsActive,
                updatedLocation.CompanyId,
                updatedLocation.Company?.Name,
                updatedLocation.LocationAdmins?.Count ?? 0,
                updatedLocation.LocationOperators?.Count ?? 0
            );

            return Ok(responseDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating Location {LocationId}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /*
     * DELETE /api/locations/{id} - Delete location
     * Only database delete - no Auth0 involved
     */
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin")]
    [Tags("Location Management")]
    public async Task<IActionResult> DeleteLocation(Guid id)
    {
        var location = await _locationsService.GetLocationByIdAsync(id);

        if (location == null)
            return NotFound($"Location with ID {id} not found");

        try
        {
            await _locationsService.DeleteLocationAsync(id);

            _logger.LogInformation("Deleted Location {LocationId}", id);

            return Ok(new { message = "Location deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting Location");
            return StatusCode(500, "An unexpected error occurred");
        }
    }
}
