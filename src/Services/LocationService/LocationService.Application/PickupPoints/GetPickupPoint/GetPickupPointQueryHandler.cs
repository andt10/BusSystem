using LocationService.Application.PickupPoints.ListPickupPoints;
using LocationService.Domain.Locations;
using MediatR;

namespace LocationService.Application.PickupPoints.GetPickupPoint;

public sealed class GetPickupPointQueryHandler(ILocationRepository repo)
    : IRequestHandler<GetPickupPointQuery, PickupPointDto?>
{
    public async Task<PickupPointDto?> Handle(GetPickupPointQuery request, CancellationToken cancellationToken)
    {
        var point = await repo.GetPickupPointByIdAsync(request.Id, cancellationToken);
        return point is null ? null : new PickupPointDto(point.Id, point.DistrictId, point.Name);
    }
}
