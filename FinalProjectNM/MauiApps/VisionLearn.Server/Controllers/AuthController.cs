using Microsoft.AspNetCore.Mvc;
using VisionLearn.Server.DTOs;
using VisionLearn.Server.Services;

namespace VisionLearn.Server.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterRequestDto request)
    {
        var result = await _auth.RegisterAsync(request);

        if (result.Status == AuthStatus.UsernameTaken)
        {
            return Conflict(new { message = "שם המשתמש כבר תפוס" });
        }

        return Ok(result.Response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto request)
    {
        var result = await _auth.LoginAsync(request);

        if (result.Status != AuthStatus.Success)
        {
            return Unauthorized(new { message = "שם משתמש או סיסמה שגויים" });
        }

        return Ok(result.Response);
    }
}
