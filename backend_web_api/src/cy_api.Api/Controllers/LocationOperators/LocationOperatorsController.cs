using cy_api.Api.DTO.LocationOperator;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.LocationOperators;

/*
 * LocationOperator controller - handles HTTP only
 * All business logic is in ILocationOperatorManagementService
 */
[ApiController]
[Route("api/location-operators")]
public class LocationOperatorsController : ControllerBase
{
    private readonly ILocationOperatorManagementService _managementService;
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ILogger<LocationOperatorsController> _logger;
    private readonly IConfiguration _configuration;

    public LocationOperatorsController(
        ILocationOperatorManagementService managementService,
        IAuth0ManagementService auth0Service,
        ILogger<LocationOperatorsController> logger,
        IConfiguration configuration)
    {
        _managementService = managementService;
        _auth0Service = auth0Service;
        _logger = logger;
        _configuration = configuration;
    }

    // POST /api/location-operators - Create operator
    [HttpPost]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin")]
    [Tags("Location Operator Management")]
    public async Task<ActionResult<LocationOperatorDto>> CreateLocationOperator(CreateLocationOperatorDto dto)
    {
        try
        {
            var invitationResultUrl = _configuration["Auth0:InvitationResultUrl"] 
                ?? throw new InvalidOperationException("Auth0:InvitationResultUrl not configured");
            
            var operator_ = await _managementService.CreateLocationOperatorAsync(
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.LocationId,
                invitationResultUrl
            );
            
            var auth0User = await _auth0Service.GetUserAsync(operator_.ExternalId);
            
            var responseDto = new LocationOperatorDto(
                operator_.Id,
                operator_.ExternalId,
                auth0User.Name ?? $"{dto.FirstName} {dto.LastName}",
                operator_.Email,
                auth0User.EmailVerified,
                operator_.IsActive,
                operator_.LocationId,
                operator_.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                operator_.Location?.Name,
                operator_.Company?.Name
            );
            
            return CreatedAtAction(nameof(GetLocationOperator), new { id = operator_.Id }, responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create LocationOperator");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating LocationOperator");
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    // GET /api/location-operators/{id} - Get single operator
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin")]
    [Tags("Location Operator Management")]
    public async Task<ActionResult<LocationOperatorDto>> GetLocationOperator(Guid id)
    {
        var operator_ = await _managementService.GetLocationOperatorByIdAsync(id);
        
        if (operator_ == null)
            return NotFound($"LocationOperator with ID {id} not found");

        var auth0User = await _auth0Service.GetUserAsync(operator_.ExternalId);
        
        var dto = new LocationOperatorDto(
            operator_.Id,
            operator_.ExternalId,
            auth0User.Name ?? operator_.Email,
            operator_.Email,
            auth0User.EmailVerified,
            operator_.IsActive,
            operator_.LocationId,
            operator_.CompanyId,
            auth0User.CreatedAt,
            auth0User.UpdatedAt,
            auth0User.LastLogin,
            operator_.Location?.Name,
            operator_.Company?.Name
        );

        return Ok(dto);
    }

    // GET /api/location-operators - List all operators
    [HttpGet]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin")]
    [Tags("Location Operator Management")]
    public async Task<ActionResult<IEnumerable<LocationOperatorDto>>> GetLocationOperators()
    {
        var operators = await _managementService.GetAllLocationOperatorsAsync();
        var dtos = new List<LocationOperatorDto>();
        
        foreach (var operator_ in operators)
        {
            var auth0User = await _auth0Service.GetUserAsync(operator_.ExternalId);
            
            dtos.Add(new LocationOperatorDto(
                operator_.Id,
                operator_.ExternalId,
                auth0User.Name ?? operator_.Email,
                operator_.Email,
                auth0User.EmailVerified,
                operator_.IsActive,
                operator_.LocationId,
                operator_.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                operator_.Location?.Name,
                operator_.Company?.Name
            ));
        }
        
        return Ok(dtos);
    }

    // PUT /api/location-operators/{id} - Update operator
    [HttpPut("{id:guid}")]
    [AllowAnonymous] // TODO: Remove for production
    // [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin")]
    [Tags("Location Operator Management")]
    public async Task<ActionResult<LocationOperatorDto>> UpdateLocationOperator(Guid id, UpdateLocationOperatorDto dto)
    {
        try
        {
            var operator_ = await _managementService.UpdateLocationOperatorAsync(
                id,
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.LocationId,
                dto.IsActive
            );
            
            var auth0User = await _auth0Service.GetUserAsync(operator_.ExternalId);
            
            var responseDto = new LocationOperatorDto(
                operator_.Id,
                operator_.ExternalId,
                auth0User.Name ?? operator_.Email,
                operator_.Email,
                auth0User.EmailVerified,
                operator_.IsActive,
                operator_.LocationId,
                operator_.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                operator_.Location?.Name,
                operator_.Company?.Name
            );
            
            return Ok(responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "LocationOperator not found");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating LocationOperator {OperatorId}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    // DELETE /api/location-operators/{id} - Delete operator
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin")]
    [Tags("Location Operator Management")]
    public async Task<IActionResult> DeleteLocationOperator(Guid id)
    {
        try
        {
            await _managementService.DeleteLocationOperatorAsync(id);
            return Ok(new { message = "Location operator deleted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "LocationOperator not found");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting LocationOperator");
            return StatusCode(500, "An unexpected error occurred");
        }
    }
}
