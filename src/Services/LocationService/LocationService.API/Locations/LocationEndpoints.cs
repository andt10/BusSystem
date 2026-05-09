using LocationService.Application.Districts.CreateDistrict;
using LocationService.Application.Districts.DeleteDistrict;
using LocationService.Application.Districts.ListDistricts;
using LocationService.Application.PickupPoints.CreatePickupPoint;
using LocationService.Application.PickupPoints.ListPickupPoints;
using LocationService.Application.Waypoints.CreateWaypoint;
using LocationService.Application.Waypoints.ListWaypoints;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LocationService.API.Locations;

public static class LocationEndpoints
{
    public static WebApplication MapLocationEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/locations");

        g.MapPost("/districts", async ([FromBody] CreateDistrictRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(new CreateDistrictCommand(body.Name), ct);
            return Results.Created($"/api/locations/districts/{id}", new { id });
        });

        g.MapGet("/districts", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListDistrictsQuery(), ct)));

        g.MapDelete("/districts/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteDistrictCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        g.MapPost("/pickup-points", async ([FromBody] CreatePickupPointRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(new CreatePickupPointCommand(body.DistrictId, body.Name), ct);
            return Results.Created($"/api/locations/pickup-points/{id}", new { id });
        });

        g.MapGet("/pickup-points", async ([FromQuery] Guid? districtId, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListPickupPointsQuery(districtId), ct)));

        g.MapPost("/waypoints", async ([FromBody] CreateWaypointRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateWaypointCommand(body.PickupPointId, body.Latitude, body.Longitude, body.Sequence), ct);
            return Results.Created($"/api/locations/waypoints/{id}", new { id });
        });

        g.MapGet("/waypoints", async ([FromQuery] Guid pickupPointId, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListWaypointsQuery(pickupPointId), ct)));

        return app;
    }
}

public sealed record CreateDistrictRequest(string Name);
public sealed record CreatePickupPointRequest(Guid DistrictId, string Name);
public sealed record CreateWaypointRequest(Guid PickupPointId, double Latitude, double Longitude, int Sequence);
