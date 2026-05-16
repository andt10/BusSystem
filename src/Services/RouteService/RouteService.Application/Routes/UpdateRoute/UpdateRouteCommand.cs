using MediatR;
using RouteService.Domain.Routes;

namespace RouteService.Application.Routes.UpdateRoute;

public sealed record UpdateRouteCommand(Guid Id, string Name, RouteType RouteType, decimal DistanceKm) : IRequest<bool>;
