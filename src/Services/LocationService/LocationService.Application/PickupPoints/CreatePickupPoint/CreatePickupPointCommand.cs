using MediatR;

namespace LocationService.Application.PickupPoints.CreatePickupPoint;

public sealed record CreatePickupPointCommand(Guid DistrictId, string Name) : IRequest<Guid>;
