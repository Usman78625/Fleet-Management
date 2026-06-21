using System.Security.Claims;
using FleetManagement.Api.DTOs;
using FleetManagement.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FleetManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [EnableRateLimiting("auth")]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await authService.RegisterAsync(request);
        if (!result.Success)
            return Conflict(new { message = result.Error });

        return CreatedAtAction(nameof(Me), result.Response);
    }

    [EnableRateLimiting("auth")]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await authService.LoginAsync(request);
        if (!result.Success)
            return Unauthorized(new { message = result.Error });

        return Ok(result.Response);
    }

    /// <summary>Returns the currently authenticated user (drives the nav header).</summary>
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new UserDto
        {
            Id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
                           ?? User.FindFirstValue("sub") ?? "0"),
            Name = User.Identity?.Name ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty
        });
    }
}
