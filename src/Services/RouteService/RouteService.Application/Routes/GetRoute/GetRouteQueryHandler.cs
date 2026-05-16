using MediatR;
using RouteService.Application.Routes.GetRoutes;
using RouteService.Domain.Routes;

namespace RouteService.Application.Routes.GetRoute;

public sealed class GetRouteQueryHandler(IRouteRepository routes)
    : IRequestHandler<GetRouteQuery, RouteDto?>
{
    public async Task<RouteDto?> Handle(GetRouteQuery request, CancellationToken cancellationToken)
    {
        var route = await routes.GetByIdAsync(request.Id, cancellationToken);
        return route is null
            ? null
            : new RouteDto(route.Id, route.Name, route.RouteType.ToString(), route.DistanceKm, route.CreatedAt);
    }
}
