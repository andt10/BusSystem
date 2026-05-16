using System.Security.Claims;

namespace BookingService.API.Auth;

public static class BookingUserContext
{
    public const string AdminRole = "Admin";

    public static bool TryGetUserId(ClaimsPrincipal user, out Guid userId)
    {
        userId = default;
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return !string.IsNullOrEmpty(sub) && Guid.TryParse(sub, out userId);
    }

    public static bool IsAdmin(ClaimsPrincipal user) =>
        user.IsInRole(AdminRole);
}
