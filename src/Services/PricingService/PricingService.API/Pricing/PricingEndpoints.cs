using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PricingService.Application.FuelPrices;
using PricingService.Application.PricingRules;
using PricingService.Application.Quote;

namespace PricingService.API.Pricing;

public static class PricingEndpoints
{
    public static WebApplication MapPricingEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/pricing");

        g.MapPost("/quote", async ([FromBody] QuoteRequest body, ISender sender, CancellationToken ct) =>
        {
            var quote = await sender.Send(
                new GetPricingQuoteCommand(
                    body.SupplierId,
                    body.RouteType,
                    body.VehicleType,
                    body.DistanceKm,
                    body.AsOf ?? DateOnly.FromDateTime(DateTime.UtcNow)),
                ct);
            return Results.Ok(quote);
        });

        g.MapGet("/fuel-prices", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListFuelPricesQuery(), ct)));

        g.MapGet("/fuel-prices/latest", async ([FromQuery] DateOnly? asOf, ISender sender, CancellationToken ct) =>
        {
            var date = asOf ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var dto = await sender.Send(new GetLatestFuelPriceQuery(date), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("/fuel-prices", async ([FromBody] CreateFuelPriceRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateFuelPriceCommand(body.Date, body.PricePerLiter, body.FuelType, body.Source), ct);
            return Results.Created($"/api/pricing/fuel-prices/{id}", new { id });
        });

        g.MapDelete("/fuel-prices/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteFuelPriceCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        g.MapGet("/rules", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListPricingRulesQuery(), ct)));

        g.MapPost("/rules", async ([FromBody] CreatePricingRuleRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreatePricingRuleCommand(
                    body.Name,
                    body.SupplierId,
                    body.RouteType,
                    body.VehicleType,
                    body.MinDistanceKm,
                    body.MaxDistanceKm,
                    body.RatePerKmVnd,
                    body.FuelAdjustmentCoefficient,
                    body.EffectiveFrom,
                    body.EffectiveTo),
                ct);
            return Results.Created($"/api/pricing/rules/{id}", new { id });
        });

        g.MapPut("/rules/{id:guid}", async ([FromRoute] Guid id, [FromBody] UpdatePricingRuleRequest body, ISender sender, CancellationToken ct) =>
        {
            var updated = await sender.Send(
                new UpdatePricingRuleCommand(
                    id,
                    body.Name,
                    body.SupplierId,
                    body.RouteType,
                    body.VehicleType,
                    body.MinDistanceKm,
                    body.MaxDistanceKm,
                    body.RatePerKmVnd,
                    body.FuelAdjustmentCoefficient,
                    body.EffectiveFrom,
                    body.EffectiveTo),
                ct);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("/rules/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeletePricingRuleCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record QuoteRequest(
    Guid? SupplierId,
    RouteType RouteType,
    VehicleType VehicleType,
    decimal DistanceKm,
    DateOnly? AsOf);

public sealed record CreateFuelPriceRequest(DateOnly Date, decimal PricePerLiter, string FuelType, string Source);

public sealed record CreatePricingRuleRequest(
    string Name,
    Guid? SupplierId,
    RouteType? RouteType,
    VehicleType VehicleType,
    decimal? MinDistanceKm,
    decimal? MaxDistanceKm,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo);

public sealed record UpdatePricingRuleRequest(
    string Name,
    Guid? SupplierId,
    RouteType? RouteType,
    VehicleType VehicleType,
    decimal? MinDistanceKm,
    decimal? MaxDistanceKm,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo);
