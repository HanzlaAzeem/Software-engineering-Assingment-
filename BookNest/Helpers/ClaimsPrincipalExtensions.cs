using System.Security.Claims;

namespace BookNest.Helpers;

/// <summary>Convenience helpers for reading the signed-in member's claims.</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>Returns the signed-in member's id, or null if not signed in.</summary>
    public static int? GetMemberId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }
}
