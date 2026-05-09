using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Waypoints.CreateWaypoint;

public sealed class CreateWaypointCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<CreateWaypointCommand, Guid>
{
    public async Task<Guid> Handle(CreateWaypointCommand request, CancellationToken cancellationToken)
    {
        var w = Waypoint.Create(request.PickupPointId, request.Latitude, request.Longitude, request.Sequence);
        await repo.AddWaypointAsync(w, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"locations:waypoints:{request.PickupPointId}", cancellationToken);
        return w.Id;
    }
}
