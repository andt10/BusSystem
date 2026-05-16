using System.Security.Claims;
using MediatR;
using NotificationService.Application.InApp;

namespace NotificationService.API.Notifications;

public static class InAppNotificationEndpoints
{
    public static WebApplication MapInAppNotificationEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/notifications").RequireAuthorization();

        g.MapGet("/me", async (
            HttpContext http,
            ISender sender,
            bool? unreadOnly,
            int? page,
            int? pageSize,
            CancellationToken ct) =>
        {
            if (!TryGetUserId(http.User, out var userId))
                return Results.Unauthorized();

            var result = await sender.Send(
                new GetMyNotificationsQuery(userId, unreadOnly, page ?? 1, pageSize ?? 20),
                ct);
            return Results.Ok(result);
        });

        g.MapGet("/me/unread-count", async (HttpContext http, ISender sender, CancellationToken ct) =>
        {
            if (!TryGetUserId(http.User, out var userId))
                return Results.Unauthorized();

            var count = await sender.Send(new GetMyUnreadCountQuery(userId), ct);
            return Results.Ok(new { count });
        });

        g.MapPatch("/{id:guid}/read", async (Guid id, HttpContext http, ISender sender, CancellationToken ct) =>
        {
            if (!TryGetUserId(http.User, out var userId))
                return Results.Unauthorized();

            var ok = await sender.Send(new MarkNotificationReadCommand(userId, id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out Guid userId)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return Guid.TryParse(sub, out userId);
    }
}
