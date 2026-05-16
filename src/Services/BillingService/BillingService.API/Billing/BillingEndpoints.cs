using BillingService.Application.Billing.AddBillingLine;
using BillingService.Application.Billing.ApproveBillingPeriod;
using BillingService.Application.Billing.CalculateBillingPeriod;
using BillingService.Application.Billing.CloseBillingPeriod;
using BillingService.Application.Billing.DeleteBillingLine;
using BillingService.Application.Billing.DeleteBillingPeriod;
using BillingService.Application.Billing.GetBillingPeriod;
using BillingService.Application.Billing.ListBillingPeriods;
using BillingService.Application.Billing.OpenBillingPeriod;
using BillingService.Application.Export;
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

        g.MapGet("", async ([FromQuery] int? year, [FromQuery] int? month, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListBillingPeriodsQuery(year, month), ct)));

        g.MapGet("{periodId:guid}", async (Guid periodId, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetBillingPeriodQuery(periodId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async ([FromBody] OpenPeriodRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(new OpenBillingPeriodCommand(body.Year, body.Month, body.SupplierId), ct);
            return Results.Created($"/api/billing/periods/{id}", new { id });
        });

        g.MapDelete("{periodId:guid}", async (Guid periodId, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteBillingPeriodCommand(periodId), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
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

        g.MapDelete("{periodId:guid}/lines/{lineId:guid}", async (Guid periodId, Guid lineId, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteBillingLineCommand(periodId, lineId), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        g.MapPost("{periodId:guid}/calculate", async (Guid periodId, ISender sender, CancellationToken ct) =>
        {
            var total = await sender.Send(new CalculateBillingPeriodCommand(periodId), ct);
            return Results.Ok(new { totalCostVnd = total });
        });

        g.MapPost("{periodId:guid}/approve", async (Guid periodId, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new ApproveBillingPeriodCommand(periodId), ct);
            return ok ? Results.NoContent() : Results.BadRequest();
        });

        g.MapPost("{periodId:guid}/close", async (Guid periodId, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new CloseBillingPeriodCommand(periodId), ct);
            return ok ? Results.NoContent() : Results.BadRequest();
        });

        g.MapGet("{periodId:guid}/export", async (
            Guid periodId,
            [FromQuery] string format,
            ISender sender,
            CancellationToken ct) =>
        {
            try
            {
                var file = await sender.Send(new ExportBillingPeriodPdfQuery(periodId, format), ct);
                return file is null
                    ? Results.NotFound()
                    : Results.File(file.Content, file.ContentType, file.FileName);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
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
