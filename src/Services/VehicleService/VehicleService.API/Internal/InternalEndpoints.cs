using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Application.Assignments;
using VehicleService.Application.Internal;

namespace VehicleService.API.Internal;

public static class InternalEndpoints
{
    public static WebApplication MapInternalEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/internal/suppliers");

        g.MapGet("{supplierId:guid}/pricing-snapshot", async (
            Guid supplierId,
            [FromQuery] VehicleType vehicleType,
            [FromQuery] DateOnly? asOf,
            ISender sender,
            CancellationToken ct) =>
        {
            var dto = await sender.Send(
                new GetSupplierPricingSnapshotQuery(supplierId, vehicleType, asOf ?? DateOnly.FromDateTime(DateTime.UtcNow)),
                ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        var vehicles = app.MapGroup("/internal/vehicles");
        vehicles.MapGet("{vehicleId:guid}/availability", async (
            Guid vehicleId,
            [FromQuery] DateOnly date,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new CheckVehicleAvailabilityQuery(vehicleId, date), ct)));

        var assignments = app.MapGroup("/internal/assignments");
        assignments.MapPost("", async ([FromBody] InternalTripAssignmentRequest body, ISender sender, CancellationToken ct) =>
        {
            try
            {
                var id = await sender.Send(
                    new CreateTripAssignmentCommand(
                        body.BookingId,
                        body.VehicleId,
                        body.DriverId,
                        body.TravelDate,
                        body.ActualDepartureAt), ct);
                return Results.Created($"/api/vehicles/assignments/{id}", new { id });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = "Cannot create assignment", detail = ex.Message });
            }
        });

        return app;
    }
}

public sealed record InternalTripAssignmentRequest(
    Guid BookingId,
    Guid VehicleId,
    Guid DriverId,
    DateOnly TravelDate,
    DateTimeOffset? ActualDepartureAt);
