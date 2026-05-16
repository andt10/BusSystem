using MediatR;
using RouteService.Application.Routes.GetRoutes;

namespace RouteService.Application.Routes.GetRoute;

public sealed record GetRouteQuery(Guid Id) : IRequest<RouteDto?>;
