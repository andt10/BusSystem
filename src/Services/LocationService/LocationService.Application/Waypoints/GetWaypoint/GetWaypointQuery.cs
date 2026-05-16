using LocationService.Application.Waypoints.ListWaypoints;
using MediatR;

namespace LocationService.Application.Waypoints.GetWaypoint;

public sealed record GetWaypointQuery(Guid Id) : IRequest<WaypointDto?>;
