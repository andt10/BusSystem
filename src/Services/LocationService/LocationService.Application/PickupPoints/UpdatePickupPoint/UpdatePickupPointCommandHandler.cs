using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.PickupPoints.UpdatePickupPoint;

public sealed class UpdatePickupPointCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<UpdatePickupPointCommand, bool>
{
    public async Task<bool> Handle(UpdatePickupPointCommand request, CancellationToken cancellationToken)
    {
        var point = await repo.GetPickupPointByIdAsync(request.Id, cancellationToken);
        if (point is null)
            return false;

        var district = await repo.GetDistrictByIdAsync(request.DistrictId, cancellationToken);
        if (district is null)
            return false;

        var previousDistrictId = point.DistrictId;
        point.Update(request.DistrictId, request.Name);
        await uow.SaveChangesAsync(cancellationToken);

        await cache.RemoveAsync("locations:districts:all", cancellationToken);
        await cache.RemoveAsync($"locations:pickups:{previousDistrictId}", cancellationToken);
        await cache.RemoveAsync($"locations:pickups:{request.DistrictId}", cancellationToken);
        await cache.RemoveAsync("locations:pickups:null", cancellationToken);
        return true;
    }
}
