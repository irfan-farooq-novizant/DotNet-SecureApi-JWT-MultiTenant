using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    [Authorize]
    [HttpGet("internal")]
    public IActionResult Internal()
    {
        return Ok("You accessed a protected internal endpoint!");
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok("Public endpoint - no auth required");
    }
}