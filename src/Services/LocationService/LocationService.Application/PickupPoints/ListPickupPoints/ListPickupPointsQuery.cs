using MediatR;

namespace LocationService.Application.PickupPoints.ListPickupPoints;

public sealed record ListPickupPointsQuery(Guid? DistrictId) : IRequest<IReadOnlyList<PickupPointDto>>;

public sealed record PickupPointDto(Guid Id, Guid DistrictId, string Name);
