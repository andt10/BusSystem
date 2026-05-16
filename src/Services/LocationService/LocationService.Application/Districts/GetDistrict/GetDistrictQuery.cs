using LocationService.Application.Districts.ListDistricts;
using MediatR;

namespace LocationService.Application.Districts.GetDistrict;

public sealed record GetDistrictQuery(Guid Id) : IRequest<DistrictDto?>;
