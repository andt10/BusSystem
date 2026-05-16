using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchedulingService.Application;

namespace SchedulingService.API.Scheduling;

public static class TripScheduleEndpoints
{
    public static WebApplication MapTripScheduleEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/scheduling/trips");

        g.MapGet("", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListTripSchedulesQuery(), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetTripScheduleQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async ([FromBody] TripScheduleRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateTripScheduleCommand(body.RouteId, body.ScheduledAt, body.Notes, body.IsActive), ct);
            return Results.Created($"/api/scheduling/trips/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] TripScheduleRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateTripScheduleCommand(id, body.RouteId, body.ScheduledAt, body.Notes, body.IsActive), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteTripScheduleCommand(id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record TripScheduleRequest(Guid RouteId, DateTimeOffset ScheduledAt, string? Notes, bool IsActive);
