using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Waypoints.UpdateWaypoint;

public sealed class UpdateWaypointCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<UpdateWaypointCommand, bool>
{
    public async Task<bool> Handle(UpdateWaypointCommand request, CancellationToken cancellationToken)
    {
        var waypoint = await repo.GetWaypointByIdAsync(request.Id, cancellationToken);
        if (waypoint is null)
            return false;

        waypoint.Update(request.Latitude, request.Longitude, request.Sequence);
        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"locations:waypoints:{waypoint.PickupPointId}", cancellationToken);
        return true;
    }
}
