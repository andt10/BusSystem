using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Waypoints.DeleteWaypoint;

public sealed class DeleteWaypointCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<DeleteWaypointCommand, bool>
{
    public async Task<bool> Handle(DeleteWaypointCommand request, CancellationToken cancellationToken)
    {
        var waypoint = await repo.GetWaypointByIdAsync(request.Id, cancellationToken);
        if (waypoint is null)
            return false;

        var pickupPointId = waypoint.PickupPointId;
        var deleted = await repo.DeleteWaypointAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"locations:waypoints:{pickupPointId}", cancellationToken);
        return true;
    }
}
