using LocationService.Domain;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Districts.UpdateDistrict;

public sealed class UpdateDistrictCommandHandler(
    ILocationRepository repo,
    ILocationUnitOfWork uow,
    IDistributedCache cache) : IRequestHandler<UpdateDistrictCommand, bool>
{
    public async Task<bool> Handle(UpdateDistrictCommand request, CancellationToken cancellationToken)
    {
        var district = await repo.GetDistrictByIdAsync(request.Id, cancellationToken);
        if (district is null)
            return false;

        district.Rename(request.Name);
        await uow.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync("locations:districts:all", cancellationToken);
        return true;
    }
}
