using Amazon.S3.Model;
using cy_api.Api.DTO.Games;
using cy_api.Api.DTO.Games.FormSubmissions;
using cy_api.Api.DTO.PricePlans;
using cy_api.Api.Extensions.OptionsClasses;
using cy_api.Domain.Interfaces.Games;
using cy_api.Domain.Interfaces.PricePlans;
using cy_api.Domain.Models.Games;
using cy_api.Domain.Services.Games;
using cy_api.Domain.Services.Helpers;
using cy_api.Domain.Interfaces.Games;
using cy_api.Infrastructure.Interfaces.Helpers;
using cy_api.Infrastructure.Services.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers.Games;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly IGamePersistanceService _gps;
    private readonly ISpacesService _spaces;
    private readonly IPricePlanPersistanceService _ppps;
    private readonly IGameCreationService _gcs;
    
    public GamesController(IGamePersistanceService gps, ISpacesService spaces, IPricePlanPersistanceService ppps,  IGameCreationService gcs)
    {
        _gps = gps;
        _spaces = spaces;
        _ppps = ppps;
        _gcs = gcs;
    }

    private string ResourcePathExtractor(string url, string desiredPath)
    {
        if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(desiredPath))
            return string.Empty;

        var uri = new Uri(url);
        var path = uri.AbsolutePath; 
        
        var index = path.IndexOf(desiredPath, StringComparison.Ordinal);
        if (index == -1)
            return string.Empty;
            
        return path.Substring(index);
    }

    
    
    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [AllowAnonymous]
    [HttpGet("fetch-all-games")]
    [Tags("AdminDash-208 View games")]
    public async Task<ActionResult<ICollection<GameCompleteInformationDto>>> GetGames(CancellationToken ct = default)
    {
        var result = new HashSet<GameCompleteInformationDto>();
        try
        {
            var games = await _gps.GetAllGamesAsync(ct);
            foreach (var game in games)
            {
                var doc = await _spaces.GetJsonDocumentAsStringAsync(game.ManifestKey, "manifest.json", ct);
                if (string.IsNullOrEmpty(doc))
                    continue;
                
                var completeInfo = JsonToObject.JsonToObjectConvert<GameCompleteInformationDto>(doc);

                if (completeInfo is null)
                {
                    Console.WriteLine($"Error converting document to object {typeof(GameCompleteInformationDto)}");
                    continue;
                }
                
                var planId = game.PricePlanId;
                var plan = await _ppps.FetchBasicPricePlanByIdAsync(planId, ct);
                if (plan.Id == Guid.Empty || string.IsNullOrEmpty(plan.Name))
                    continue;
                var planDto = new BasicPricePlanOverviewDto(plan.Id, plan.PriceoOre, plan.Name, plan.Description,
                    plan.Editable);
                completeInfo = completeInfo with { BasicPricePlanOverview = planDto };
                result.Add(completeInfo);
            }
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, "An internal server error occurred while processing the request.");
        }
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-204 Add game")]
    [HttpPost("add-game")]
    public async Task<IActionResult> AddGame([FromBody] AddGameFormSubmission submission,
        CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Error with form data");
        
        var data = submission with
        {
            Name = submission.Name.RemoveMultipleSpacesRegex(), 
            GameType =  submission.GameType.RemoveMultipleSpacesRegex(),
            Description = submission.Description.RemoveMultipleSpacesRegex(),
            Location = submission.Location.RemoveMultipleSpacesRegex(),
            PricePlanId = submission.PricePlanId.RemoveMultipleSpacesRegex()
        };
        
        if (!Guid.TryParse(data.PricePlanId, out var pricePlanId))
            return BadRequest("Invalid price plan id");
        
        if (!GameTypeHelper.GameTypeIsValid(data.GameType))
            return BadRequest("Invalid game type");
        
        if(!Uri.IsWellFormedUriString(data.Location, UriKind.Absolute))
            return BadRequest("Invalid game location");
        
        var gameId = Guid.NewGuid();
        if (await _gps.GameExistsAsync(gameId, ct))
            return StatusCode(500, "An internal server error occurred while processing the request.");
        
        var manifest = _gcs.CreateManifestFromFormSubmission(gameId, data.Name, data.Version, data.GameType,
            data.Location, data.Description, data.SupportedArcadeModes);
        
        var doc = JsonToObject.ObjectToJsonConvert(manifest);
        if (doc is null)
            return StatusCode(500, "An internal server error occurred while processing the request.");

        var key = _spaces.Options.Prefix;
        
        if (key is null) 
            return StatusCode(500, "An internal server error occurred while processing the request.");
        
        if(!key.EndsWith('/'))
            key += "/";
        
        var manifestUploaded = await _spaces.AddManifestAsync(key, gameId + "/manifest.json", doc, ct);
        Console.WriteLine(key +  gameId + "/manifest.json");
        Console.WriteLine(key +  gameId);
        
        if(!manifestUploaded)
            return StatusCode(500, "An internal server error occurred while processing the request.");
        
        var game = _gcs.CreateGameFromManifest(manifest, key + gameId, pricePlanId);
        if  (game is null) 
            return StatusCode(500, "An internal server error occurred while processing the request.");
        
        var resultOfAddingToDb = await _gps.AddGameAsync(game, ct);
        if (!resultOfAddingToDb)
        {
            await _spaces.DeleteObjectAsync(game.ManifestKey, ct: ct);
            return StatusCode(500, "An internal server error occurred while processing the request.");
        }
        return NoContent();
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-206 Delete game")]
    [HttpDelete("delete-game/{id}")]
    public async Task<ActionResult> DeleteGame(Guid id, CancellationToken ct = default)
    {
        var game =  await _gps.GetGameByIdAsync(id, ct);
        if (game.Id == Guid.Empty || string.IsNullOrEmpty(game.ManifestKey))
            return BadRequest("Game not found");

        if (!await _spaces.DeleteObjectAsync(game.ManifestKey, ct: ct))
            return StatusCode(500, "Unable to delete game from spaces.");
        
        if (await _gps.RemoveGameByIdAsync(id, ct))
            return NoContent();
        
        return StatusCode(500, "An internal server error occurred while processing the request.");
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-205 Update game")]
    [HttpPost("update-game")]
    public async Task<ActionResult> EditGame([FromBody] EditGameSubmission submission, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest("Error with form data");
        
        var data = submission with
        {
            Id = submission.Id.RemoveMultipleSpacesRegex(),
            Name = submission.Name.RemoveMultipleSpacesRegex(), 
            GameType =  submission.GameType.RemoveMultipleSpacesRegex(),
            Description = submission.Description.RemoveMultipleSpacesRegex(),
            Location = submission.Location.RemoveMultipleSpacesRegex(),
            PricePlanId = submission.PricePlanId.RemoveMultipleSpacesRegex()
        };
        
        if (!Guid.TryParse(data.Id, out var gameId))
            return BadRequest("Invalid game id");
        
        if (!Guid.TryParse(data.PricePlanId, out var pricePlanId))
            return BadRequest("Invalid price plan id");
        
        if (!GameTypeHelper.GameTypeIsValid(data.GameType))
            return BadRequest("Invalid game type");
        
        if(!Uri.IsWellFormedUriString(data.Location, UriKind.Absolute))
            return BadRequest("Invalid game location");
        
        var game = await _gps.GetGameByIdAsync(gameId, ct);
        if (game.Id ==  Guid.Empty ||  string.IsNullOrEmpty(game.ManifestKey))
            return BadRequest("Game not found");
        
        var json = await _spaces.GetJsonDocumentAsStringAsync(game.ManifestKey, "manifest.json", ct);
        if (string.IsNullOrEmpty(json))
            return StatusCode(500, "Unable to get game manifest.");
        
        var manifest = JsonToObject.JsonToObjectConvert<GameManifest>(json);
        if (manifest is null)
            return StatusCode(500, "Unable to process game manifest.");

        bool manifestUpdated = manifest.Name != data.Name || manifest.GameType != data.GameType || manifest.Version != data.Version ||
                               manifest.Description != data.Description || manifest.Location != data.Location || manifest.SupportedArcadeModes !=  data.SupportedArcadeModes;

        bool pricePlanUpdated = game.PricePlanId != pricePlanId;
        
        if (!manifestUpdated && !pricePlanUpdated)
            return BadRequest("No updated detected");
        
        bool resultOfManifestUpdate = true;
        bool resultOfDbUpdate = true;
        if (manifestUpdated)
        {
           manifest.Name = data.Name;
           manifest.GameType = data.GameType;
           manifest.Description = data.Description;
           manifest.Location = data.Location; 
           manifest.Version = data.Version;
           manifest.SupportedArcadeModes = data.SupportedArcadeModes;
           
           var doc = JsonToObject.ObjectToJsonConvert(manifest);
           if (doc is null)
               return BadRequest("Error with game manifest");
           
           resultOfManifestUpdate = await _spaces.AddManifestAsync(game.ManifestKey, "manifest.json", doc, ct);
        }
        
        if (pricePlanUpdated && resultOfManifestUpdate)
        {
            resultOfDbUpdate = await _gps.UpdateGamePricePlan(gameId, pricePlanId, ct);
        }

        if (resultOfDbUpdate && resultOfManifestUpdate)
            return Ok();
        
        return StatusCode(500, "An internal server error occurred while processing the request.");
    }
    
    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-205 Update game")]
    [HttpPost("{gameId}/images")]
    public async Task<IActionResult> UploadImage(Guid gameId, [FromQuery] string imageType, IFormFile file, CancellationToken ct = default)
    {
        var game =  await _gps.GetGameByIdAsync(gameId, ct);
        if (game.Id == Guid.Empty || string.IsNullOrEmpty(game.ManifestKey))
            return BadRequest(new {message = "Game not found" });
        
        if (string.IsNullOrWhiteSpace(imageType))
            return BadRequest(new {message = "Error with image type" });
        
        imageType = imageType.RemoveMultipleSpacesRegex();
        if (!ImageUploadOptions.AllowedImageGroups.Contains(imageType))
            return BadRequest(new {message = "Invalid image type. Must be 'Main' or 'Other'" });
        
        if (file.Length == 0)
            return BadRequest(new {message ="File is empty"});
        
        if (file.Length > ImageUploadOptions.MaxFileSizeBytes)
            return BadRequest(new {message ="File is too large"});

        if (!ImageUploadOptions.AllowedContentTypes.Contains(file.ContentType))
            return BadRequest(new {message ="Invalid file type"});
        
        await using var stream = file.OpenReadStream();
        var imageUrl = await _spaces.UploadToImageSpaces(stream, file.FileName, file.ContentType, game.ManifestKey, ct);
        
        if (String.IsNullOrEmpty(imageUrl))
            return StatusCode(500, "Error uploading image.");
        
        var json = await _spaces.GetJsonDocumentAsStringAsync(game.ManifestKey, "manifest.json", ct);
        if (string.IsNullOrEmpty(json))
            return StatusCode(500, "Unable to get game manifest.");
        
        var manifest = JsonToObject.JsonToObjectConvert<GameManifest>(json);
        if (manifest is null)
            return StatusCode(500, "Unable to process game manifest.");
        
        bool manifestUpdated = false;
        bool resultOfManifestUpdateToSpaces = true;

        if (imageType == ImageUploadOptions.OptionMain)
        {
            if (manifest.Images.Main is not null)
            {
                var key = ResourcePathExtractor(manifest.Images.Main, "images/");
                await _spaces.DeleteObjectAsync(game.ManifestKey, key, ct);
            }
            manifest.Images.Main = imageUrl;
            manifestUpdated = true;
        }
        else
        {
            if (!manifest.Images.Other.Contains(imageUrl))
            {
                manifest.Images.Other.Add(imageUrl);
                manifestUpdated = true;
            }
        }

        if (manifestUpdated)
        {
            var doc = JsonToObject.ObjectToJsonConvert(manifest);
            if (doc is null)
                return StatusCode(500, "An error occurred while processing the request.");
            
            resultOfManifestUpdateToSpaces = await _spaces.AddManifestAsync(game.ManifestKey, "manifest.json", doc, ct);
        }
        
        if  (!resultOfManifestUpdateToSpaces)
            return StatusCode(500, "An error occurred while processing the request.");

        return NoContent();
    }

    [Authorize(Roles = "arcade:NewbringerAdmin")]
    [Tags("AdminDash-205 Update game")]
    [HttpDelete("{gameId}/delete-image")]
    public async Task<IActionResult> DeleteImage(Guid gameId, [FromQuery] string imageUrl,
        CancellationToken ct = default)
    {
        if(!Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute))
            return BadRequest("Invalid game location");
        
        var game =  await _gps.GetGameByIdAsync(gameId, ct);
        if (game.Id == Guid.Empty || string.IsNullOrEmpty(game.ManifestKey))
            return BadRequest("Game not found");
        
        var json = await _spaces.GetJsonDocumentAsStringAsync(game.ManifestKey, "manifest.json", ct);
        if (string.IsNullOrEmpty(json))
            return StatusCode(500, "An error fetching game manifest.");
        
        var manifest = JsonToObject.JsonToObjectConvert<GameManifest>(json);
        if (manifest is null)
            return StatusCode(500, "An error processing game manifest.");

        if (manifest.Images.Main is null && manifest.Images.Other.Count == 0)
            return NoContent();
        
        if(!(manifest.Images.Main == imageUrl.ToLower() || manifest.Images.Other.Contains(imageUrl.ToLower())) )
            return BadRequest("Invalid image url");

        if (manifest.Images.Main is not null && manifest.Images.Main.ToLower() == imageUrl.ToLower())
        {
            manifest.Images.Main = null;
        }
        else if (manifest.Images.Other.Count > 0)
        {
            var index = manifest.Images.Other.IndexOf(imageUrl);
            if (index > -1)
            {
                manifest.Images.Other.RemoveAt(index);
            }
        }
        
        var doc = JsonToObject.ObjectToJsonConvert(manifest);
        if (doc is null)
            return StatusCode(500, "An error processing game manifest.");
           
        var resultOfManifestUpdate = await _spaces.AddManifestAsync(game.ManifestKey, "manifest.json", doc, ct);
        if (!resultOfManifestUpdate)
            return StatusCode(500, "An error occurred while processing the request.");
        
        var key = ResourcePathExtractor(imageUrl, "images/");
        var resultOfDelete = await _spaces.DeleteObjectAsync(game.ManifestKey, key, ct);
        
        /*For extension:
          - If the deletion failed, then place in a deleter queue that tries to delete periodically 
         */
        
        return NoContent();
    }
    
}