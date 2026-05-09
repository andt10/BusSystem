using MediatR;

namespace LocationService.Application.Waypoints.CreateWaypoint;

public sealed record CreateWaypointCommand(Guid PickupPointId, double Latitude, double Longitude, int Sequence)
    : IRequest<Guid>;
