using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Application.Suppliers;
using VehicleService.Domain.Suppliers;

namespace VehicleService.API.Suppliers;

public static class SupplierEndpoints
{
    public static WebApplication MapSupplierEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/vehicles/suppliers");

        g.MapGet("", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListSuppliersQuery(), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetSupplierQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async ([FromBody] CreateSupplierRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateSupplierCommand(body.Name, body.ContractNo, body.FuelAdjustmentCoefficient), ct);
            return Results.Created($"/api/vehicles/suppliers/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] UpdateSupplierRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateSupplierCommand(id, body.Name, body.ContractNo, body.FuelAdjustmentCoefficient), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteSupplierCommand(id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapPost("{supplierId:guid}/tiers", async (Guid supplierId, [FromBody] CreateTierRequest body, ISender sender, CancellationToken ct) =>
        {
            var tierId = await sender.Send(
                new CreatePricingTierCommand(supplierId, body.VehicleType, body.RatePerKmVnd, body.EffectiveFrom, body.EffectiveTo), ct);
            return Results.Created($"/api/vehicles/suppliers/{supplierId}/tiers/{tierId}", new { id = tierId });
        });

        g.MapPut("tiers/{tierId:guid}", async (Guid tierId, [FromBody] UpdateTierRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdatePricingTierCommand(tierId, body.VehicleType, body.RatePerKmVnd, body.EffectiveFrom, body.EffectiveTo), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("tiers/{tierId:guid}", async (Guid tierId, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeletePricingTierCommand(tierId), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record CreateSupplierRequest(string Name, string ContractNo, decimal FuelAdjustmentCoefficient);
public sealed record UpdateSupplierRequest(string Name, string ContractNo, decimal FuelAdjustmentCoefficient);
public sealed record CreateTierRequest(VehicleType VehicleType, decimal RatePerKmVnd, DateOnly EffectiveFrom, DateOnly? EffectiveTo);
public sealed record UpdateTierRequest(VehicleType VehicleType, decimal RatePerKmVnd, DateOnly EffectiveFrom, DateOnly? EffectiveTo);
