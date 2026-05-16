using LocationService.Application.PickupPoints.ListPickupPoints;
using MediatR;

namespace LocationService.Application.PickupPoints.GetPickupPoint;

public sealed record GetPickupPointQuery(Guid Id) : IRequest<PickupPointDto?>;
