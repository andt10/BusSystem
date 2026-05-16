using MediatR;
using VehicleService.Application.UsageLogs;

namespace VehicleService.API.Usage;

public static class UsageLogEndpoints
{
    public static WebApplication MapUsageLogEndpoints(this WebApplication app)
    {
        var fleet = app.MapGroup("/api/vehicles/fleet");

        fleet.MapGet("usage-summary", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new GetUsageSummaryQuery(), ct)));

        fleet.MapGet("{vehicleId:guid}/usage-log", async (Guid vehicleId, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListVehicleUsageLogQuery(vehicleId), ct)));

        app.MapGet("/api/vehicles/usage", async (
            Guid? vehicleId,
            DateOnly? fromDate,
            DateOnly? toDate,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListAllUsageLogsQuery(vehicleId, fromDate, toDate), ct)));

        return app;
    }
}
