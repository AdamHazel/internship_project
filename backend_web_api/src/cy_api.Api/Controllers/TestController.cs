using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cy_api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    public TestController() {}
    
    [HttpGet("ping")]
    [AllowAnonymous]
    [Tags("Tests")]
    public IActionResult Ping() => Unauthorized("Oooops!");
    
}