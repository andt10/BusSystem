using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using RouteService.Application.Routes.UpdateRoute;
using RouteService.Domain;
using RouteService.Domain.Routes;

namespace RouteService.Application.Routes.DeleteRoute;

public sealed class DeleteRouteCommandHandler(
    IRouteRepository routes,
    IUnitOfWork unitOfWork,
    IDistributedCache cache) : IRequestHandler<DeleteRouteCommand, bool>
{
    public async Task<bool> Handle(DeleteRouteCommand request, CancellationToken cancellationToken)
    {
        var deleted = await routes.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await UpdateRouteCommandHandler.InvalidateListCacheAsync(cache, cancellationToken);
        return true;
    }
}
