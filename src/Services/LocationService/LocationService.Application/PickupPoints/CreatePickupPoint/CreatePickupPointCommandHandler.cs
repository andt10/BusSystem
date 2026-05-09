using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.PickupPoints.CreatePickupPoint;

public sealed class CreatePickupPointCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<CreatePickupPointCommand, Guid>
{
    public async Task<Guid> Handle(CreatePickupPointCommand request, CancellationToken cancellationToken)
    {
        var p = PickupPoint.Create(request.DistrictId, request.Name);
        await repo.AddPickupPointAsync(p, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync("locations:districts:all", cancellationToken);
        await cache.RemoveAsync($"locations:pickups:{request.DistrictId}", cancellationToken);
        await cache.RemoveAsync("locations:pickups:null", cancellationToken);
        return p.Id;
    }
}
