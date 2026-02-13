using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using cy_api.Api.DTO.Auth;
using cy_api.Api.Extensions.OptionsClasses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace cy_api.Api.Controllers.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IOptionsSnapshot<JwtSettings> _jwtSettings;

    public AuthController(
        IOptionsSnapshot<JwtSettings> jwtSettings
    )
    {
        _jwtSettings = jwtSettings;
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<MeResponseDto> GetMe()
    {
        var user = HttpContext.User;

        var idStr = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var email = user.FindFirstValue(_jwtSettings.Value.UserEmail) ?? "";
        var roles = user.FindAll(_jwtSettings.Value.ClaimsUri).Select(r => r.Value);
        
        if (string.IsNullOrWhiteSpace(idStr))
            return Unauthorized("Invalid credentials");
        
        return Ok(new MeResponseDto(idStr, email, roles));
    }
    
    [HttpGet("admin-ping")]
    [Authorize(Policy = "AdminPolicy")]
    public IActionResult AdminPing() => Ok(new { ok = true });
    
    [HttpGet("operator-ping")]
    [Authorize(Policy = "OperatorPolicy")]
    public IActionResult OperatorPing() => Ok(new { ok = true });
}