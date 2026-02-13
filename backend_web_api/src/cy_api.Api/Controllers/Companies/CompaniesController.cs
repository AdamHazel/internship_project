using cy_api.Api.DTO.Company;
using cy_api.Api.DTO.CompanyAdmin;
using cy_api.Domain.Interfaces.Auth0;
using cy_api.Domain.Interfaces.Companies;
using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Records.CompanyAdmin;
using cy_api.Domain.Services.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.Companies;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyPersistenceService _cps;
    private readonly ICompanyCreationService _ccs;
    private readonly ICompanyAdminPersistenceService _caps;
    private readonly IAuth0ManagementService _auth;
    
    public CompaniesController(ICompanyPersistenceService cps, ICompanyCreationService ccs, ICompanyAdminPersistenceService caps, IAuth0ManagementService auth)
    {
        _cps = cps;
        _ccs = ccs;
        _caps = caps;
        _auth = auth;
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-202 View Companies")]
    [HttpGet("fetch-all-companies")]
    public async Task<ActionResult<ICollection<CompanyInformationWithLocationNamesAndCompanyAdminsDto>>> FetchAllCompanies(CancellationToken ct = default)
    {
        try
        {
            var oveviews = await _cps.GetAllCompaniesAsync(ct);
            return Ok(oveviews
                .Select(ci => new CompanyInformationWithLocationNamesAndCompanyAdminsDto(ci.Id, ci.Name, ci.ContactEmail,
                    ci.LastUpdatedAt, ci.LocationCount, ci.Locations)));
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An internal server error occurred while processing the request." });
        }
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-201 Add Company")]
    [HttpPost("add-company")]
    public async Task<IActionResult> AddCompany([FromBody] CreateCompanyDto submission, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid form data");

        if (await _cps.CompanyExistsByNameAsync(submission.Name, ct))
            return BadRequest("A company with this name already exists");

        var company = _ccs.CreateCompany(Guid.NewGuid(), submission.Name, submission.ContactEmail);
        if (company.Id == Guid.Empty)
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "Not able to add game. Internal error occured" });
        
        if (!await _cps.AddCompanyAsync(company, ct))
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { message = "Not able to add game. Internal error occured" });
        
        return NoContent();
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-203 Delete Company")]
    [HttpDelete("delete-company/{id}")]
    public async Task<ActionResult> DeleteCompany(Guid id, CancellationToken ct = default)
    {
        if (!await _cps.CompanyExistsByIdAsync(id, ct))
            return NoContent();
        
        if (await _cps.RemoveCompanyByIdAsync(id, ct))
            return NoContent();
        
        return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An internal server error occurred while processing the request." });
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-207 Edit Company")]
    [HttpPost("update-company")]
    public async Task<IActionResult> UpdateCompany([FromBody] UpdateCompanyDto submission,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Error with form data");

        var data = submission with
        {
            ContactEmail = submission.ContactEmail.RemoveMultipleSpacesRegex(),
            Name = submission.Name.RemoveMultipleSpacesRegex(),
        };

        if (!await _cps.CompanyExistsByIdAsync(data.Id, ct))
            return BadRequest("Company not found");

        if (!await _cps.UpdateCompanyInformationAsync(data.Id, data.Name, data.ContactEmail, ct))
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An internal server error occurred while processing the request." });
        
        return NoContent();
    }

    [AllowAnonymous]
    [Tags("AdminDash-209 Add admin to company")]
    [HttpGet("fetch-all-company-admins")]
    public async Task<ActionResult<CompanyAdminsByCompanyIdDto>> FetchAllCompanyAdmins(
        CancellationToken ct = default)
    {
        var companies = await _cps.GetAllCompanyIdsAsync(ct);

        var companyAdminMap = companies.ToDictionary(
            c => c.Id,
            _ => new HashSet<CompanyAdminBasicInfoDto>()
        );

        foreach (var company in companies)
        {
            var connectedAdminsIds = await _caps.GetConnectedAdminIdsAsync(company.Id , ct);
            if (connectedAdminsIds.Any(ca => ca.UserId == Guid.Empty))
                return StatusCode(500, "Internal server error");

            foreach (var admin in connectedAdminsIds)
            {
                var adminDetails = await _auth.GetUserAsync(admin.ExternalId);
                if (adminDetails == null)
                    return StatusCode(500, "Unable to get admin information");
                
                var finalDetails = new CompanyAdminBasicInfoDto(admin.UserId, adminDetails.Name, adminDetails.Email);
                companyAdminMap[company.Id].Add(finalDetails);
            }
        }
        
        var result = new CompanyAdminsByCompanyIdDto(companyAdminMap);
        return  Ok(result);
    }
    
}