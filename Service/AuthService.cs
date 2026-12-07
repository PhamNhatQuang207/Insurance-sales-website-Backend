using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BIC_be.Configuration;
using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Service;

public class AuthService(
    ApplicationDbContext context,
    IOptions<AppSettings> appSettingsOptions,
    IPasswordHasher<User> passwordHasher,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly AppSettings _appSettings = appSettingsOptions.Value;

    public async Task<User?> RegisterAsync(UserRegisterDto request, CancellationToken ct = default)
    {
        if (await context.Users.AnyAsync(u => u.Username == request.Username, ct))
        {
            return null;
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            FullName = request.FullName,
            CreatedAt = DateTime.UtcNow,
            Role = "User"
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        await context.Users.AddAsync(user, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Registered new user {Username} (Id: {UserId})", user.Username, user.Id);
        return user;
    }

    public async Task<TokenResponseDto?> LoginAsync(UserDto request, CancellationToken ct = default)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username, ct);
        if (user is null)
        {
            return null;
        }

        var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return await CreateTokenResponseAsync(user, ct);
    }

    public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken ct = default)
    {
        var user = await ValidateRefreshTokenAsync(request.UserId, request.RefreshToken, ct);
        if (user is null)
        {
            return null;
        }

        return await CreateTokenResponseAsync(user, ct);
    }

    private async Task<TokenResponseDto> CreateTokenResponseAsync(User user, CancellationToken ct)
    {
        return new TokenResponseDto
        {
            AccessToken = CreateToken(user),
            RefreshToken = await GenerateAndSaveRefreshTokenAsync(user, ct)
        };
    }

    private async Task<User?> ValidateRefreshTokenAsync(int userId, string refreshToken, CancellationToken ct)
    {
        var user = await context.Users.FindAsync([userId], ct);
        if (user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime < DateTime.UtcNow)
        {
            return null;
        }

        return user;
    }

    private static string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private async Task<string> GenerateAndSaveRefreshTokenAsync(User user, CancellationToken ct)
    {
        var refreshToken = GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_appSettings.RefreshTokenExpirationDays);
        await context.SaveChangesAsync(ct);
        return refreshToken;
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new("Username", user.Username),
            new("Id", user.Id.ToString()),
            new("FullName", user.FullName ?? string.Empty),
            new("Email", user.Email ?? string.Empty),
            new(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_appSettings.Token));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
        var tokenDescriptor = new JwtSecurityToken(
            issuer: _appSettings.Issuer,
            audience: _appSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_appSettings.TokenExpirationMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}
