using System.Security.Claims;

namespace BIC_be.Extensions;

/// <summary>
/// Helper extensions for reading user identity and role claims from JWT principals.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var rawId = user.FindFirst("Id")?.Value
            ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return int.TryParse(rawId, out var userId) ? userId : null;
    }

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole("Admin");
}
