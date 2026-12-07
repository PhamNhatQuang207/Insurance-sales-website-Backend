using System.ComponentModel.DataAnnotations;

namespace BIC_be.Configuration;

/// <summary>
/// Strongly-typed JWT and authentication configuration settings.
/// </summary>
public class AppSettings
{
    public const string SectionName = "AppSettings";

    [Required]
    [MinLength(64, ErrorMessage = "AppSettings:Token must be at least 64 characters for HMAC-SHA512.")]
    public string Token { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int TokenExpirationMinutes { get; set; } = 15;

    [Range(1, 90)]
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
