using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Application.Maintenance;
using VehicleService.Domain.Fleet;

namespace VehicleService.API.Maintenance;

public static class MaintenanceEndpoints
{
    public static WebApplication MapMaintenanceEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/vehicles/fleet/{vehicleId:guid}/maintenance");

        g.MapGet("", async (Guid vehicleId, ISender sender, CancellationToken ct) =>
        {
            var items = await sender.Send(new ListMaintenanceRecordsQuery(vehicleId), ct);
            return items is null ? Results.NotFound() : Results.Ok(items);
        });

        g.MapGet("{recordId:guid}", async (Guid vehicleId, Guid recordId, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetMaintenanceRecordQuery(vehicleId, recordId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async (Guid vehicleId, [FromBody] UpsertMaintenanceRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateMaintenanceRecordCommand(
                    vehicleId, body.ServiceDate, body.Type, body.CostVnd, body.Notes), ct);
            if (id is null)
                return Results.NotFound();

            return Results.Created(
                $"/api/vehicles/fleet/{vehicleId}/maintenance/{id}",
                new { id });
        });

        g.MapPut("{recordId:guid}", async (
            Guid vehicleId,
            Guid recordId,
            [FromBody] UpsertMaintenanceRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateMaintenanceRecordCommand(
                    vehicleId, recordId, body.ServiceDate, body.Type, body.CostVnd, body.Notes), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{recordId:guid}", async (Guid vehicleId, Guid recordId, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteMaintenanceRecordCommand(vehicleId, recordId), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record UpsertMaintenanceRequest(
    DateOnly ServiceDate,
    MaintenanceType Type,
    decimal CostVnd,
    string? Notes);
