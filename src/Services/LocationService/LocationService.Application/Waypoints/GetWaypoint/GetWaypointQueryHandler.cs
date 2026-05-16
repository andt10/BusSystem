using LocationService.Application.Waypoints.ListWaypoints;
using LocationService.Domain.Locations;
using MediatR;

namespace LocationService.Application.Waypoints.GetWaypoint;

public sealed class GetWaypointQueryHandler(ILocationRepository repo)
    : IRequestHandler<GetWaypointQuery, WaypointDto?>
{
    public async Task<WaypointDto?> Handle(GetWaypointQuery request, CancellationToken cancellationToken)
    {
        var waypoint = await repo.GetWaypointByIdAsync(request.Id, cancellationToken);
        return waypoint is null
            ? null
            : new WaypointDto(waypoint.Id, waypoint.PickupPointId, waypoint.Latitude, waypoint.Longitude, waypoint.Sequence);
    }
}
