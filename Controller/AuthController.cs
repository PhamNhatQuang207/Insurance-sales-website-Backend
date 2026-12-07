using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyInsuranceApi.Models;

namespace BIC_be.Controller;

[Route("[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<User>> Register(UserRegisterDto request, CancellationToken ct)
    {
        var user = await authService.RegisterAsync(request, ct);
        if (user is null)
        {
            return BadRequest("User already exists");
        }

        return Ok(new { message = "register complete" });
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseDto>> Login(UserDto request, CancellationToken ct)
    {
        var result = await authService.LoginAsync(request, ct);
        if (result is null)
        {
            return BadRequest("Invalid username or password");
        }

        return Ok(result);
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<TokenResponseDto>> RefreshToken(
        RefreshTokenRequestDto request,
        CancellationToken ct)
    {
        var result = await authService.RefreshTokenAsync(request, ct);
        if (result is null || string.IsNullOrEmpty(result.RefreshToken) || string.IsNullOrEmpty(result.AccessToken))
        {
            return BadRequest("Invalid refresh token");
        }

        return Ok(result);
    }

    [Authorize]
    [HttpGet]
    public IActionResult AuthenticatedOnlyEndpoint()
    {
        return Ok("You are authenticated");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin-only")]
    public IActionResult AdminOnlyEndpoint()
    {
        return Ok("You are Admin");
    }
}
