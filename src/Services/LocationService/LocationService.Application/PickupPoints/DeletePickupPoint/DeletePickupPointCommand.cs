using MediatR;

namespace LocationService.Application.PickupPoints.DeletePickupPoint;

public sealed record DeletePickupPointCommand(Guid Id) : IRequest<bool>;
