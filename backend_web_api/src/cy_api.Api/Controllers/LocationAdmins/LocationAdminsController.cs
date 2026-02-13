using cy_api.Api.DTO.LocationAdmin;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.LocationAdmins;

/*
 * LocationAdmin controller - handles HTTP only
 * All business logic is in ILocationAdminManagementService
 */
[ApiController]
[Route("api/location-admins")]
public class LocationAdminsController : ControllerBase
{
    private readonly ILocationAdminManagementService _managementService;
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ILogger<LocationAdminsController> _logger;
    private readonly IConfiguration _configuration;

    public LocationAdminsController(
        ILocationAdminManagementService managementService,
        IAuth0ManagementService auth0Service,
        ILogger<LocationAdminsController> logger,
        IConfiguration configuration)
    {
        _managementService = managementService;
        _auth0Service = auth0Service;
        _logger = logger;
        _configuration = configuration;
    }

    // POST /api/location-admins - Create location admin
    [HttpPost]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Admin Management")]
    public async Task<ActionResult<LocationAdminDto>> CreateLocationAdmin(CreateLocationAdminDto dto)
    {
        try
        {
            var invitationResultUrl = _configuration["Auth0:InvitationResultUrl"] 
                ?? throw new InvalidOperationException("Auth0:InvitationResultUrl not configured");
            
            var admin = await _managementService.CreateLocationAdminAsync(
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.LocationId,
                invitationResultUrl
            );
            
            var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
            
            var responseDto = new LocationAdminDto(
                admin.Id,
                admin.ExternalId,
                auth0User.Name ?? $"{dto.FirstName} {dto.LastName}",
                admin.Email,
                auth0User.EmailVerified,
                admin.IsActive,
                admin.LocationId,
                admin.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                admin.Location?.Name,
                admin.Company?.Name
            );
            
            return CreatedAtAction(nameof(GetLocationAdmin), new { id = admin.Id }, responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create LocationAdmin");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating LocationAdmin");
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    // GET /api/location-admins/{id} - Get single admin
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Admin Management")]
    public async Task<ActionResult<LocationAdminDto>> GetLocationAdmin(Guid id)
    {
        var admin = await _managementService.GetLocationAdminByIdAsync(id);
        
        if (admin == null)
            return NotFound($"LocationAdmin with ID {id} not found");

        var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
        
        var dto = new LocationAdminDto(
            admin.Id,
            admin.ExternalId,
            auth0User.Name ?? admin.Email,
            admin.Email,
            auth0User.EmailVerified,
            admin.IsActive,
            admin.LocationId,
            admin.CompanyId,
            auth0User.CreatedAt,
            auth0User.UpdatedAt,
            auth0User.LastLogin,
            admin.Location?.Name,
            admin.Company?.Name
        );

        return Ok(dto);
    }

    // GET /api/location-admins - List all admins
    [HttpGet]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Admin Management")]
    public async Task<ActionResult<IEnumerable<LocationAdminDto>>> GetLocationAdmins()
    {
        var admins = await _managementService.GetAllLocationAdminsAsync();
        var dtos = new List<LocationAdminDto>();
        
        foreach (var admin in admins)
        {
            var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
            
            dtos.Add(new LocationAdminDto(
                admin.Id,
                admin.ExternalId,
                auth0User.Name ?? admin.Email,
                admin.Email,
                auth0User.EmailVerified,
                admin.IsActive,
                admin.LocationId,
                admin.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                admin.Location?.Name,
                admin.Company?.Name
            ));
        }
        
        return Ok(dtos);
    }

    // PUT /api/location-admins/{id} - Update admin
    [HttpPut("{id:guid}")]
    [AllowAnonymous] // TODO: Remove for production
    // [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Admin Management")]
    public async Task<ActionResult<LocationAdminDto>> UpdateLocationAdmin(Guid id, UpdateLocationAdminDto dto)
    {
        try
        {
            var admin = await _managementService.UpdateLocationAdminAsync(
                id,
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.LocationId,
                dto.IsActive
            );
            
            var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
            
            var responseDto = new LocationAdminDto(
                admin.Id,
                admin.ExternalId,
                auth0User.Name ?? admin.Email,
                admin.Email,
                auth0User.EmailVerified,
                admin.IsActive,
                admin.LocationId,
                admin.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                admin.Location?.Name,
                admin.Company?.Name
            );
            
            return Ok(responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "LocationAdmin not found");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating LocationAdmin {AdminId}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    // DELETE /api/location-admins/{id} - Delete admin
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "arcade:NewbringerAdmin,arcade:CompanyAdmin,arcade:LocationAdmin")]
    [Tags("Location Admin Management")]
    public async Task<IActionResult> DeleteLocationAdmin(Guid id)
    {
        try
        {
            await _managementService.DeleteLocationAdminAsync(id);
            return Ok(new { message = "Location admin deleted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "LocationAdmin not found");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting LocationAdmin");
            return StatusCode(500, "An unexpected error occurred");
        }
    }
}
