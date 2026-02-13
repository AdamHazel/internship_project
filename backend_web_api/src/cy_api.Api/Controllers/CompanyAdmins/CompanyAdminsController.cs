using cy_api.Api.Constants;
using cy_api.Api.DTO.CompanyAdmin;
using cy_api.Api.DTO.CompanyAdmin.FormSubmissions;
using cy_api.Api.Services.Helpers;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Interfaces.Users;
using cy_api.Domain.Interfaces.Users.SystemUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.CompanyAdmins;

// CompanyAdmin controller - handles HTTP only
// All business logic is in ICompanyAdminManagementService
[ApiController]
[Route("api/[controller]")]
public class CompanyAdminsController : ControllerBase
{
    // private readonly ICompanyAdminManagementService _managementService;
    private readonly IAuth0ManagementService _auth0Service;
    private readonly ILogger<CompanyAdminsController> _logger;
    private readonly IConfiguration _configuration;
    private readonly ICompanyPersistenceService _cps;
    private readonly ISystemUserCreationService _sucs;
    private readonly ISystemUserPersistenceService _sups;
    private readonly ICompanyAdminPersistenceService _caps;

    public CompanyAdminsController(
        // ICompanyAdminManagementService managementService,
        IAuth0ManagementService auth0Service,
        ICompanyPersistenceService cps,
        ICompanyAdminPersistenceService caps,
        ILogger<CompanyAdminsController> logger,
        IConfiguration configuration,
        ISystemUserCreationService sucs,
        ISystemUserPersistenceService sups)
    {
        // _managementService = managementService;
        _auth0Service = auth0Service;
        _logger = logger;
        _configuration = configuration;
        _cps = cps;
        _sups = sups;
        _sucs = sucs;
        _caps = caps;
    }

    [AllowAnonymous]
    [Tags("AdminDash-209 Add admin to company")]
    [HttpPost("add-company-admin")]
    public async Task<IActionResult> CreateCompanyAdmin([FromBody] AddCompanyAdminSubmission submission, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Error in form");
        
        if (! await _cps.CompanyExistsByIdAsync(submission.CompanyId))
            return BadRequest("Company not found");
        
        var userAuth0Id = await _auth0Service.GetUserIdByEmailAsync(submission.AdminEmail);
        if (userAuth0Id == null)
        {
            userAuth0Id = await _auth0Service.CreateUserAsync(submission.AdminEmail, submission.AdminName.Trim(),
                 null, new[] { Auth0RoleNames.CompanyAdmin });
            
            if (string.IsNullOrEmpty(userAuth0Id) || string.IsNullOrWhiteSpace(userAuth0Id))
                return StatusCode(500, "Internal server error");
        }
        else
        {
            var resultOfUpdatingRoles = await _auth0Service.AssignRolesToUserAsync(userAuth0Id, new []{Auth0RoleNames.CompanyAdmin}, ct);
            if (!resultOfUpdatingRoles)
                return StatusCode(500, "Unable to assign roles to user");
        }

        var systemUser = await _sups.GetSystemUserByAuth0IdAsync(userAuth0Id, ct);
        if (systemUser.Id == Guid.Empty || systemUser.ExternalId.Equals(string.Empty))
        {
            systemUser = _sucs.CreateSystemUser(userAuth0Id);
            var addUserToDbResult = await _sups.AddSystemUserAsync(systemUser, ct);
            if (!addUserToDbResult)
                return StatusCode(500, "Internal server error");
        }
        
        if (await _caps.CompanyAdminExistsAsync(submission.CompanyId, systemUser.Id, ct))
            return BadRequest("Company admin already exists");

        var addCompanyAdminToDbResult = await _caps.AddCompanyAdminFromExistingUserAsync(submission.CompanyId, systemUser.Id, ct);
        if (!addCompanyAdminToDbResult)
            return StatusCode(500, "Internal server error");

        return NoContent();
    }

    [AllowAnonymous]
    [Tags("AdminDash-214 Remove admin from company")]
    [HttpDelete("{companyId}/delete-company-admin")]
    public async Task<IActionResult> DeleteCompanyAdmin(Guid companyId, [FromQuery] string userId,
        CancellationToken ct = default)
    {
        
        if (!Guid.TryParse(userId, out Guid adminUserId))
            return BadRequest("Invalid user id");

        if (!await _caps.CompanyAdminExistsAsync(companyId, adminUserId, ct))
            return BadRequest("Company admin not found");
        
        if (!await _caps.RemoveCompanyAdminAsync(companyId, adminUserId, ct))
            return StatusCode(500, "Unable to remove company admin from db");

        // Check to see if user is a company admin for another company
        if (await _caps.UserIsACompanyAdminAsync(adminUserId, ct))
            return NoContent();
        
        var user = await _sups.GetSystemUserByIdAsync(adminUserId, ct);
        if (user.Id == Guid.Empty || user.ExternalId.Equals(string.Empty))
            return StatusCode(500, "Internal server error");
        
        if (!await _auth0Service.RemoveRolesFromUserAsync(user.ExternalId, new[] { Auth0RoleNames.CompanyAdmin }, ct))
            return StatusCode(500, "Unable to remove roles from user");
        
        // For extension: Check if system user is also another type of admin or operator. If not, delete user from auth0 and db
        
        return NoContent();
    }

    /*// POST /api/companyadmins - Create company admin
    [HttpPost]
    // [Authorize(Policy = "AdminPolicy")]
    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [AllowAnonymous] // TODO: Remove for production
    [Tags("Company Admin Management")]
    public async Task<ActionResult<CompanyAdminDto>> CreateCompanyAdmin(CreateCompanyAdminDto dto)
    {
        try
        {
            var invitationResultUrl = _configuration["Auth0:InvitationResultUrl"] 
                ?? throw new InvalidOperationException("Auth0:InvitationResultUrl not configured");
            
            var admin = await _managementService.CreateCompanyAdminAsync(
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.CompanyId,
                invitationResultUrl
            );
            
            var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
            
            var responseDto = new CompanyAdminDto(
                admin.Id,
                admin.ExternalId,
                auth0User.Name ?? $"{dto.FirstName} {dto.LastName}",
                admin.Email,
                auth0User.EmailVerified,
                admin.IsActive,
                admin.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                admin.Company?.Name
            );
            
            return CreatedAtAction(nameof(GetCompanyAdmin), new { id = admin.Id }, responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to create CompanyAdmin");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating CompanyAdmin");
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    // GET /api/companyadmins/{id} - Get single admin
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "AdminPolicy")]
    [Tags("Company Admin Management")]
    public async Task<ActionResult<CompanyAdminDto>> GetCompanyAdmin(Guid id)
    {
        var admin = await _managementService.GetCompanyAdminByIdAsync(id);
        
        if (admin == null)
            return NotFound($"CompanyAdmin with ID {id} not found");

        var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
        
        var dto = new CompanyAdminDto(
            admin.Id,
            admin.ExternalId,
            auth0User.Name ?? admin.Email,
            admin.Email,
            auth0User.EmailVerified,
            admin.IsActive,
            admin.CompanyId,
            auth0User.CreatedAt,
            auth0User.UpdatedAt,
            auth0User.LastLogin,
            admin.Company?.Name
        );

        return Ok(dto);
    }

    // GET /api/companyadmins - List all admins
    [HttpGet]
    [Authorize(Policy = "AdminPolicy")]
    [Tags("Company Admin Management")]
    public async Task<ActionResult<IEnumerable<CompanyAdminDto>>> GetCompanyAdmins()
    {
        var admins = await _managementService.GetAllCompanyAdminsAsync();
        var dtos = new List<CompanyAdminDto>();
        
        foreach (var admin in admins)
        {
            var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
            
            dtos.Add(new CompanyAdminDto(
                admin.Id,
                admin.ExternalId,
                auth0User.Name ?? admin.Email,
                admin.Email,
                auth0User.EmailVerified,
                admin.IsActive,
                admin.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                admin.Company?.Name
            ));
        }
        
        return Ok(dtos);
    }

    // PUT /api/companyadmins/{id} - Update admin
    [HttpPut("{id:guid}")]
    [AllowAnonymous] // TODO: Remove for production
    // [Authorize(Policy = "AdminPolicy")]
    [Tags("Company Admin Management")]
    public async Task<ActionResult<CompanyAdminDto>> UpdateCompanyAdmin(Guid id, UpdateCompanyAdminDto dto)
    {
        try
        {
            var admin = await _managementService.UpdateCompanyAdminAsync(
                id,
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.IsActive
            );
            
            var auth0User = await _auth0Service.GetUserAsync(admin.ExternalId);
            
            var responseDto = new CompanyAdminDto(
                admin.Id,
                admin.ExternalId,
                auth0User.Name ?? admin.Email,
                admin.Email,
                auth0User.EmailVerified,
                admin.IsActive,
                admin.CompanyId,
                auth0User.CreatedAt,
                auth0User.UpdatedAt,
                auth0User.LastLogin,
                admin.Company?.Name
            );
            
            return Ok(responseDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "CompanyAdmin not found");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating CompanyAdmin {AdminId}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    // DELETE /api/companyadmins/{id} - Delete admin
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminPolicy")]
    [Tags("Company Admin Management")]
    public async Task<IActionResult> DeleteCompanyAdmin(Guid id)
    {
        try
        {
            await _managementService.DeleteCompanyAdminAsync(id);
            return Ok(new { message = "Company admin deleted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "CompanyAdmin not found");
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting CompanyAdmin");
            return StatusCode(500, "An unexpected error occurred");
        }
    }*/
}