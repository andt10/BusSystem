using LocationService.Application.Districts.ListDistricts;
using LocationService.Domain.Locations;
using MediatR;

namespace LocationService.Application.Districts.GetDistrict;

public sealed class GetDistrictQueryHandler(ILocationRepository repo)
    : IRequestHandler<GetDistrictQuery, DistrictDto?>
{
    public async Task<DistrictDto?> Handle(GetDistrictQuery request, CancellationToken cancellationToken)
    {
        var district = await repo.GetDistrictByIdAsync(request.Id, cancellationToken);
        return district is null ? null : new DistrictDto(district.Id, district.Name);
    }
}
