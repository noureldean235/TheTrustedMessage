using Microsoft.AspNetCore.Mvc;
using TheTrustedMessage.Data;
using TheTrustedMessage.DTOs;
using TheTrustedMessage.Services;

namespace TheTrustedMessage.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    LabStore store,
    TokenService tokenService) : ControllerBase
{
    [HttpGet("accounts")]
    public IActionResult Accounts()
    {
        return Ok(store.Users.Select(user => new
        {
            user.Username,
            user.Email,
            user.Role
        }));
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = store.Users.FirstOrDefault(item =>
            item.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase) &&
            item.Password == request.Password);

        if (user is null)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(new
        {
            token = tokenService.CreateToken(user),
            user = new { user.Id, user.Username, user.Email, user.Role }
        });
    }
}
