using MediatR;
using VehicleService.Application.Assignments;

namespace VehicleService.API.Assignments;

public static class AssignmentEndpoints
{
    public static WebApplication MapAssignmentEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/vehicles/assignments");

        g.MapGet("", async (DateOnly fromDate, DateOnly toDate, Guid? driverId, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListTripAssignmentsQuery(fromDate, toDate, driverId), ct)));

        return app;
    }
}
