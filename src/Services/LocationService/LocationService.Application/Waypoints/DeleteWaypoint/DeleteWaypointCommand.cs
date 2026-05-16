using MediatR;

namespace LocationService.Application.Waypoints.DeleteWaypoint;

public sealed record DeleteWaypointCommand(Guid Id) : IRequest<bool>;
