using System.Text;
using System.Text.Json;
using Bus.BuildingBlocks.Common.Paging;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using RouteService.Domain.Routes;

namespace RouteService.Application.Routes.GetRoutes;

public sealed class GetRoutesQueryHandler(IRouteRepository routes, IDistributedCache cache)
    : IRequestHandler<GetRoutesQuery, PagedResult<RouteDto>>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<PagedResult<RouteDto>> Handle(GetRoutesQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"routes:list:{request.Page}:{request.PageSize}";
        var cached = await cache.GetAsync(cacheKey, cancellationToken);
        if (cached is not null)
        {
            var fromCache = JsonSerializer.Deserialize<PagedResult<RouteDto>>(cached, JsonOptions);
            if (fromCache is not null)
                return fromCache;
        }

        var (items, total) = await routes.ListAsync(request.Page, request.PageSize, cancellationToken);
        var dtos = items.Select(r => new RouteDto(r.Id, r.Name, r.RouteType.ToString(), r.DistanceKm, r.CreatedAt)).ToList();
        var result = new PagedResult<RouteDto>
        {
            Items = dtos,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = total
        };

        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(result, JsonOptions));
        await cache.SetAsync(cacheKey, bytes, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
        }, cancellationToken);

        return result;
    }
}
