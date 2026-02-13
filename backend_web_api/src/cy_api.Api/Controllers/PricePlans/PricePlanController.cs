using cy_api.Api.DTO.PricePlans;
using cy_api.Api.DTO.PricePlans.FormSubmissions;
using cy_api.Domain.Interfaces.PricePlans;
using cy_api.Domain.Services.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.PricePlans;

[ApiController]
[Route("api/[controller]")]
public class PricePlanController : ControllerBase
{
    private readonly IPricePlanPersistanceService _ppps;
    private readonly IPricePlanGenerationService _pricePlanGeneration;

    public PricePlanController(IPricePlanPersistanceService pps,  IPricePlanGenerationService pricePlanGeneration)
    {
        _ppps = pps;
        _pricePlanGeneration = pricePlanGeneration;
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-211 View Price Plans")]
    [HttpGet("fetch-all-basic-price-plans")]
    public async Task<ActionResult<ICollection<BasicPricePlanOverviewDto>>> GetAllBasicPricePlans(
        CancellationToken ct = default)
    {
        try
        {
            var overviews = await _ppps.FetchAllBasicPricePlansAsync(ct);
            return Ok(overviews.Select(p => new BasicPricePlanOverviewDto(p.Id, p.PriceoOre, p.Name, p.Description, p.Editable)));
        }
        catch (Exception e)
        {
            return StatusCode(500, "An internal server error occurred while processing the request.");
        }
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-212 Edit Price plan")]
    [HttpPost("update-price-plan")]
    public async Task<ActionResult> EditPricePlan([FromBody] EditPricePlanSubmission submission,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Error with form data");
        
        if(!Guid.TryParse(submission.Id, out var id))
            return BadRequest("Error with price plan id");

        var data = submission with{Name = submission.Name.RemoveMultipleSpacesRegex(),  Description = submission.Description.RemoveMultipleSpacesRegex()};
        
        var price = PriceSplitUnsplitService.UnsplitPrice(data.PriceKr, data.PriceOre);
        if (await _ppps.PricePlanAlreadyExistsAsync(id, data.Name, data.Description, price, ct))
        {
            return BadRequest("Plan with these details already exists");
        }
        
        if (!await _ppps.PricePlanNameIsUniqueDifferentIdAsync(id, data.Name, ct))
            return BadRequest("Price plan with this name already exists");

        if (await _ppps.UpdatePricePlanAsync(id, data.Name, data.Description, price, ct))
            return Ok();

        return BadRequest("Update failed");
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-210 Add price plan")]
    [HttpPost("add-price-plan")]
    public async Task<ActionResult> AddPricePlan([FromBody] AddPricePlanSubmission submission,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Error with form data");
        
        var data = submission with{Name = submission.Name.RemoveMultipleSpacesRegex(), Description = submission.Description.RemoveMultipleSpacesRegex()};
        if (!await _ppps.PricePlanNameIsUniqueAsync(data.Name, ct))
            return BadRequest("Price plan with this name already exists");
        
        var price = PriceSplitUnsplitService.UnsplitPrice(data.PriceKr, data.PriceOre);
        var plan = _pricePlanGeneration.CreateBasicPricePlan(data.Name, price, data.Description);

        if (await _ppps.AddPricePlanAsync(plan, ct))
            return Ok();
        
        return StatusCode(500, "An internal server error occurred while processing the request.");
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-213 Delete price plan")]
    [HttpDelete("delete-price-plan/{id}")]
    public async Task<ActionResult> DeletePricePlan(Guid id, CancellationToken ct = default)
    {
        if (!await _ppps.PricePlanExistsByIdAsync(id, ct))
            return BadRequest("An error occured");
        
        if (await _ppps.RemovePricePlanByIdAsync(id, ct))
            return NoContent();
        
        return StatusCode(500, "An internal server error occurred while processing the request.");
    }
}