using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Districts.DeleteDistrict;


public sealed class DeleteDistrictCommandHandler(ILocationRepository repo, ILocationUnitOfWork uow, IDistributedCache cache)
    : IRequestHandler<DeleteDistrictCommand, bool>
{
    public async Task<bool> Handle(DeleteDistrictCommand request, CancellationToken cancellationToken)
    {
        var pickupPoints = await repo.ListPickupPointsAsync(request.Id, cancellationToken);
        var deleted = await repo.DeleteDistrictAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync("locations:districts:all", cancellationToken);
        await cache.RemoveAsync($"locations:pickups:{request.Id}", cancellationToken);
        await cache.RemoveAsync("locations:pickups:null", cancellationToken);

        foreach (var pickupPoint in pickupPoints)
            await cache.RemoveAsync($"locations:waypoints:{pickupPoint.Id}", cancellationToken);

        return true;
    }
}