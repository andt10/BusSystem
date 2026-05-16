using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PricingService.Application.Internal;

namespace PricingService.API.Internal;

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
            var snapshot = await sender.Send(
                new GetSupplierPricingSnapshotQuery(
                    supplierId,
                    vehicleType,
                    asOf ?? DateOnly.FromDateTime(DateTime.UtcNow)),
                ct);
            return snapshot is null ? Results.NotFound() : Results.Ok(snapshot);
        });

        return app;
    }
}
