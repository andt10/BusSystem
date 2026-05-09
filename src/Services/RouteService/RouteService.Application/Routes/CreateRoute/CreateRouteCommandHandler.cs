using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using RouteService.Domain;
using RouteService.Domain.Routes;
using RouteDomain = RouteService.Domain.Routes;

namespace RouteService.Application.Routes.CreateRoute;

public sealed class CreateRouteCommandHandler(
    IRouteRepository routes,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint,
    IDistributedCache cache) : IRequestHandler<CreateRouteCommand, Guid>
{
    public async Task<Guid> Handle(CreateRouteCommand request, CancellationToken cancellationToken)
    {
        var route = RouteDomain.Route.Create(request.Name, request.RouteType, request.DistanceKm);
        await routes.AddAsync(route, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        for (var page = 1; page <= 10; page++)
        foreach (var pageSize in new[] { 20, 50, 100 })
            await cache.RemoveAsync($"routes:list:{page}:{pageSize}", cancellationToken);

        await publishEndpoint.Publish(
            new RouteCreatedIntegrationEvent(
                route.Id,
                route.Name,
                ToContract(route.RouteType),
                route.DistanceKm,
                DateTimeOffset.UtcNow),
            cancellationToken);

        return route.Id;
    }

    private static Bus.BuildingBlocks.Contracts.Enums.RouteType ToContract(RouteDomain.RouteType t) => t switch
    {
        RouteDomain.RouteType.Daily => Bus.BuildingBlocks.Contracts.Enums.RouteType.Daily,
        RouteDomain.RouteType.OT => Bus.BuildingBlocks.Contracts.Enums.RouteType.OT,
        RouteDomain.RouteType.ShuttleBus => Bus.BuildingBlocks.Contracts.Enums.RouteType.ShuttleBus,
        _ => throw new ArgumentOutOfRangeException(nameof(t), t, null)
    };
}
