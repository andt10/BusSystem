using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using RouteService.Domain;
using RouteService.Domain.Routes;

namespace RouteService.Application.Routes.UpdateRoute;

public sealed class UpdateRouteCommandHandler(
    IRouteRepository routes,
    IUnitOfWork unitOfWork,
    IDistributedCache cache) : IRequestHandler<UpdateRouteCommand, bool>
{
    public async Task<bool> Handle(UpdateRouteCommand request, CancellationToken cancellationToken)
    {
        var route = await routes.GetByIdAsync(request.Id, cancellationToken);
        if (route is null)
            return false;

        route.Update(request.Name, request.RouteType, request.DistanceKm);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await InvalidateListCacheAsync(cache, cancellationToken);
        return true;
    }

    internal static async Task InvalidateListCacheAsync(IDistributedCache cache, CancellationToken cancellationToken)
    {
        for (var page = 1; page <= 10; page++)
        foreach (var pageSize in new[] { 20, 50, 100 })
            await cache.RemoveAsync($"routes:list:{page}:{pageSize}", cancellationToken);
    }
}
