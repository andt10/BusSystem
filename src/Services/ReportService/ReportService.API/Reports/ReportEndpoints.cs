using MediatR;
using Microsoft.AspNetCore.Mvc;
using ReportService.Application.Reports;

namespace ReportService.API.Reports;

public static class ReportEndpoints
{
    public static WebApplication MapReportEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/reports");

        g.MapGet("/vehicle-usage", async (
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to,
            ISender sender,
            CancellationToken ct) =>
        {
            var end = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var start = from ?? end.AddMonths(-1);
            if (start > end)
                return Results.BadRequest(new { error = "from must be on or before to." });
            return Results.Ok(await sender.Send(new GetVehicleUsageReportQuery(from, to), ct));
        });

        g.MapGet("/booking-summary", async (
            [FromQuery] int? year,
            [FromQuery] int? month,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetBookingSummaryReportQuery(year, month), ct)));

        g.MapGet("/cost-by-supplier", async (
            [FromQuery] int? year,
            [FromQuery] int? month,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCostBySupplierReportQuery(year, month), ct)));

        g.MapGet("/cost-by-route", async (
            [FromQuery] int? year,
            [FromQuery] int? month,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetCostByRouteReportQuery(year, month), ct)));

        g.MapGet("/vehicle-type-demand", async (
            [FromQuery] int? year,
            [FromQuery] int? month,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetVehicleTypeDemandReportQuery(year, month), ct)));

        g.MapGet("/top-routes", async (
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] int? limit,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetTopRoutesReportQuery(year, month, limit ?? 10), ct)));

        g.MapGet("/monthly-summary/{year:int}", async (int year, ISender sender, CancellationToken ct) =>
        {
            if (year is < 2000 or > 2100)
                return Results.BadRequest(new { error = "year is out of range." });
            return Results.Ok(await sender.Send(new GetMonthlySummaryReportQuery(year), ct));
        });

        g.MapGet("/annual-summary", async (
            [FromQuery] int? year,
            ISender sender,
            CancellationToken ct) =>
        {
            if (year is < 2000 or > 2100)
                return Results.BadRequest(new { error = "year is out of range." });
            return Results.Ok(await sender.Send(new GetAnnualSummaryReportQuery(year), ct));
        });

        var export = app.MapGroup("/api/reports/export");

        export.MapGet("/vehicle-usage", async (
            [FromQuery] string format,
            [FromQuery] DateOnly? from,
            [FromQuery] DateOnly? to,
            ISender sender,
            CancellationToken ct) =>
            await ExportAsync(() => sender.Send(new ExportVehicleUsageQuery(format, from, to), ct)));

        export.MapGet("/bookings", async (
            [FromQuery] string format,
            [FromQuery] int? year,
            ISender sender,
            CancellationToken ct) =>
            await ExportAsync(() => sender.Send(new ExportBookingsQuery(format, year), ct)));

        export.MapGet("/cost", async (
            [FromQuery] string format,
            [FromQuery] int year,
            ISender sender,
            CancellationToken ct) =>
            await ExportAsync(() => sender.Send(new ExportCostQuery(format, year), ct)));

        export.MapGet("/annual", async (
            [FromQuery] string format,
            [FromQuery] int year,
            ISender sender,
            CancellationToken ct) =>
            await ExportAsync(() => sender.Send(new ExportAnnualQuery(format, year), ct)));

        return app;
    }

    private static async Task<IResult> ExportAsync(Func<Task<ExportFileResult>> action)
    {
        try
        {
            var file = await action();
            return Results.File(file.Content, file.ContentType, file.FileName);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { title = ex.Message });
        }
    }
}
