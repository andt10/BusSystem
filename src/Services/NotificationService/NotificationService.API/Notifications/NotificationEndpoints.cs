using MediatR;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application;

namespace NotificationService.API.Notifications;

public static class NotificationEndpoints
{
    public static WebApplication MapNotificationEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/notifications/logs");

        g.MapGet("", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListNotificationLogsQuery(), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetNotificationLogQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async ([FromBody] NotificationLogRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateNotificationLogCommand(body.Type, body.Recipient, body.Subject, body.Status), ct);
            return Results.Created($"/api/notifications/logs/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] NotificationLogRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateNotificationLogCommand(id, body.Type, body.Recipient, body.Subject, body.Status), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteNotificationLogCommand(id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record NotificationLogRequest(string Type, string Recipient, string Subject, string Status);
