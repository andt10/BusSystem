using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Application.Fleet;
using VehicleService.Domain.Fleet;

namespace VehicleService.API.Fleet;

public static class FleetEndpoints
{
    public static WebApplication MapFleetEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/vehicles/fleet");

        g.MapGet("/features", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListVehicleFeaturesQuery(), ct)));

        g.MapGet("", async (
            ISender sender,
            Guid? categoryId,
            Guid? supplierId,
            VehicleStatus? status,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListFleetVehiclesQuery(categoryId, supplierId, status), ct)));

        g.MapGet("available", async (ISender sender, DateOnly date, Guid? categoryId, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListAvailableFleetVehiclesQuery(date, categoryId), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetFleetVehicleQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async ([FromBody] CreateFleetVehicleRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateFleetVehicleCommand(
                    body.PlateNumber,
                    body.YearOfManufacture,
                    body.Capacity,
                    body.CategoryId,
                    body.SupplierId,
                    body.FeatureIds ?? []), ct);
            return Results.Created($"/api/vehicles/fleet/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] UpdateFleetVehicleRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateFleetVehicleCommand(
                    id,
                    body.PlateNumber,
                    body.YearOfManufacture,
                    body.Capacity,
                    body.CategoryId,
                    body.SupplierId,
                    body.FeatureIds ?? []), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapPatch("{id:guid}/status", async (Guid id, [FromBody] UpdateFleetStatusRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new UpdateFleetVehicleStatusCommand(id, body.Status), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapPost("{id:guid}/image", async (Guid id, IFormFile file, ISender sender, CancellationToken ct) =>
        {
            if (file.Length == 0)
                return Results.BadRequest(new { error = "Empty file." });

            await using var stream = file.OpenReadStream();
            var path = await sender.Send(new UploadFleetVehicleImageCommand(id, stream, file.FileName), ct);
            return path is null ? Results.NotFound() : Results.Ok(new { imagePath = path });
        }).DisableAntiforgery();

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteFleetVehicleCommand(id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record CreateFleetVehicleRequest(
    string PlateNumber,
    int YearOfManufacture,
    int Capacity,
    Guid CategoryId,
    Guid SupplierId,
    IReadOnlyList<Guid>? FeatureIds);

public sealed record UpdateFleetVehicleRequest(
    string PlateNumber,
    int YearOfManufacture,
    int Capacity,
    Guid CategoryId,
    Guid SupplierId,
    IReadOnlyList<Guid>? FeatureIds);

public sealed record UpdateFleetStatusRequest(VehicleStatus Status);
