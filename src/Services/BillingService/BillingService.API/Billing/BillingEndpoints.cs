using BillingService.Application.Billing.AddBillingLine;
using BillingService.Application.Billing.CalculateBillingPeriod;
using BillingService.Application.Billing.OpenBillingPeriod;
using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using DomainRouteType = BillingService.Domain.Billing.RouteType;

namespace BillingService.API.Billing;

public static class BillingEndpoints
{
    public static WebApplication MapBillingEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/billing/periods");

        g.MapPost("", async ([FromBody] OpenPeriodRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(new OpenBillingPeriodCommand(body.Year, body.Month, body.SupplierId), ct);
            return Results.Created($"/api/billing/periods/{id}", new { id });
        });

        g.MapPost("{periodId:guid}/lines", async (
            Guid periodId,
            [FromBody] AddLineRequest body,
            ISender sender,
            CancellationToken ct) =>
        {
            var lineId = await sender.Send(
                new AddBillingLineCommand(
                    periodId,
                    body.RouteId,
                    body.VehicleId,
                    body.TripDate,
                    body.RouteType,
                    body.DistanceKm,
                    body.VehicleType),
                ct);
            return Results.Ok(new { lineId });
        });

        g.MapPost("{periodId:guid}/calculate", async (Guid periodId, ISender sender, CancellationToken ct) =>
        {
            var total = await sender.Send(new CalculateBillingPeriodCommand(periodId), ct);
            return Results.Ok(new { totalCostVnd = total });
        });

        return app;
    }
}

public sealed record OpenPeriodRequest(int Year, int Month, Guid SupplierId);

public sealed record AddLineRequest(
    Guid RouteId,
    Guid VehicleId,
    DateOnly TripDate,
    DomainRouteType RouteType,
    decimal DistanceKm,
    VehicleType VehicleType);
