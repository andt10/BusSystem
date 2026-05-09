using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Districts.CreateDistrict;

public sealed class CreateDistrictCommandHandler(ILocationRepository repo, ILocationUnitOfWork uow, IDistributedCache cache)
    : IRequestHandler<CreateDistrictCommand, Guid>
{
    public async Task<Guid> Handle(CreateDistrictCommand request, CancellationToken cancellationToken)
    {
        var d = District.Create(request.Name);
        await repo.AddDistrictAsync(d, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync("locations:districts:all", cancellationToken);
        return d.Id;
    }
}
