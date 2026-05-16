using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.PickupPoints.DeletePickupPoint;

public sealed class DeletePickupPointCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<DeletePickupPointCommand, bool>
{
    public async Task<bool> Handle(DeletePickupPointCommand request, CancellationToken cancellationToken)
    {
        var point = await repo.GetPickupPointByIdAsync(request.Id, cancellationToken);
        if (point is null)
            return false;

        var districtId = point.DistrictId;
        var deleted = await repo.DeletePickupPointAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync($"locations:pickups:{districtId}", cancellationToken);
        await cache.RemoveAsync("locations:pickups:null", cancellationToken);
        await cache.RemoveAsync($"locations:waypoints:{request.Id}", cancellationToken);
        return true;
    }
}
