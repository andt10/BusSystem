using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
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

        return app;
    }
}
