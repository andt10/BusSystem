using MediatR;

namespace LocationService.Application.Districts.ListDistricts;

public sealed record ListDistrictsQuery : IRequest<IReadOnlyList<DistrictDto>>;

public sealed record DistrictDto(Guid Id, string Name);
