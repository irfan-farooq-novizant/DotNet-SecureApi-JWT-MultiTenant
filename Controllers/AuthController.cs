using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(JwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("login")]
    public IActionResult Login()
    {
        // 🔴 DEMO ONLY: replace with DB / identity check later
        var userId = "123";
        var email = "user@test.com";

        var token = _jwtTokenService.GenerateToken(userId, email);

        return Ok(new { access_token = token });
    }
}