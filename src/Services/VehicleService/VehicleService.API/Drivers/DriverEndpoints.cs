using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Application.Drivers;
using VehicleService.Domain.Fleet;

namespace VehicleService.API.Drivers;

public static class DriverEndpoints
{
    public static WebApplication MapDriverEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/vehicles/drivers");

        g.MapGet("", async (DriverStatus? status, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListDriversQuery(status), ct)));

        g.MapGet("available", async (DateOnly date, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListAvailableDriversQuery(date), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var list = await sender.Send(new ListDriversQuery(null), ct);
            var driver = list.FirstOrDefault(d => d.Id == id);
            return driver is null ? Results.NotFound() : Results.Ok(driver);
        });

        g.MapPost("", async ([FromBody] CreateDriverRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(new CreateDriverCommand(body.FullName, body.LicenseNumber, body.Phone), ct);
            return Results.Created($"/api/vehicles/drivers/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] UpdateDriverRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateDriverCommand(id, body.FullName, body.LicenseNumber, body.Phone, body.Status), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteDriverCommand(id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record CreateDriverRequest(string FullName, string LicenseNumber, string Phone);
public sealed record UpdateDriverRequest(string FullName, string LicenseNumber, string Phone, DriverStatus Status);
