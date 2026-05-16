using LocationService.Application.Districts.CreateDistrict;
using LocationService.Application.Districts.DeleteDistrict;
using LocationService.Application.Districts.GetDistrict;
using LocationService.Application.Districts.ListDistricts;
using LocationService.Application.Districts.UpdateDistrict;
using LocationService.Application.PickupPoints.CreatePickupPoint;
using LocationService.Application.PickupPoints.DeletePickupPoint;
using LocationService.Application.PickupPoints.GetPickupPoint;
using LocationService.Application.PickupPoints.ListPickupPoints;
using LocationService.Application.PickupPoints.UpdatePickupPoint;
using LocationService.Application.Waypoints.CreateWaypoint;
using LocationService.Application.Waypoints.DeleteWaypoint;
using LocationService.Application.Waypoints.GetWaypoint;
using LocationService.Application.Waypoints.ListWaypoints;
using LocationService.Application.Waypoints.UpdateWaypoint;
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

        g.MapGet("/districts/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetDistrictQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPut("/districts/{id:guid}", async ([FromRoute] Guid id, [FromBody] UpdateDistrictRequest body, ISender sender, CancellationToken ct) =>
        {
            var updated = await sender.Send(new UpdateDistrictCommand(id, body.Name), ct);
            return updated ? Results.NoContent() : Results.NotFound();
        });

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

        g.MapGet("/pickup-points/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetPickupPointQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPut("/pickup-points/{id:guid}", async ([FromRoute] Guid id, [FromBody] UpdatePickupPointRequest body, ISender sender, CancellationToken ct) =>
        {
            var updated = await sender.Send(new UpdatePickupPointCommand(id, body.DistrictId, body.Name), ct);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("/pickup-points/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeletePickupPointCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        g.MapPost("/waypoints", async ([FromBody] CreateWaypointRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateWaypointCommand(body.PickupPointId, body.Latitude, body.Longitude, body.Sequence), ct);
            return Results.Created($"/api/locations/waypoints/{id}", new { id });
        });

        g.MapGet("/waypoints", async ([FromQuery] Guid pickupPointId, ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListWaypointsQuery(pickupPointId), ct)));

        g.MapGet("/waypoints/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetWaypointQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPut("/waypoints/{id:guid}", async ([FromRoute] Guid id, [FromBody] UpdateWaypointRequest body, ISender sender, CancellationToken ct) =>
        {
            var updated = await sender.Send(new UpdateWaypointCommand(id, body.Latitude, body.Longitude, body.Sequence), ct);
            return updated ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("/waypoints/{id:guid}", async ([FromRoute] Guid id, ISender sender, CancellationToken ct) =>
        {
            var deleted = await sender.Send(new DeleteWaypointCommand(id), ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record CreateDistrictRequest(string Name);
public sealed record UpdateDistrictRequest(string Name);
public sealed record CreatePickupPointRequest(Guid DistrictId, string Name);
public sealed record UpdatePickupPointRequest(Guid DistrictId, string Name);
public sealed record CreateWaypointRequest(Guid PickupPointId, double Latitude, double Longitude, int Sequence);
public sealed record UpdateWaypointRequest(double Latitude, double Longitude, int Sequence);
