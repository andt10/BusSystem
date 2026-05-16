using MediatR;

namespace LocationService.Application.Waypoints.UpdateWaypoint;

public sealed record UpdateWaypointCommand(Guid Id, double Latitude, double Longitude, int Sequence) : IRequest<bool>;
