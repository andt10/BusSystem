using MediatR;

namespace LocationService.Application.PickupPoints.UpdatePickupPoint;

public sealed record UpdatePickupPointCommand(Guid Id, Guid DistrictId, string Name) : IRequest<bool>;
