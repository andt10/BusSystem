using MediatR;

namespace LocationService.Application.Waypoints.ListWaypoints;

public sealed record ListWaypointsQuery(Guid PickupPointId) : IRequest<IReadOnlyList<WaypointDto>>;

public sealed record WaypointDto(Guid Id, Guid PickupPointId, double Latitude, double Longitude, int Sequence);
