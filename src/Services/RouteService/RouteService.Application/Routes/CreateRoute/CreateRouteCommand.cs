using MediatR;
using RouteDomain = RouteService.Domain.Routes;

namespace RouteService.Application.Routes.CreateRoute;

public sealed record CreateRouteCommand(string Name, RouteDomain.RouteType RouteType, decimal DistanceKm)
    : IRequest<Guid>;
