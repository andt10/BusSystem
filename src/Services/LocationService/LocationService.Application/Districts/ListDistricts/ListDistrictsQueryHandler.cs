using System.Text;
using System.Text.Json;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Districts.ListDistricts;

public sealed class ListDistrictsQueryHandler(ILocationRepository repo, IDistributedCache cache)
    : IRequestHandler<ListDistrictsQuery, IReadOnlyList<DistrictDto>>
{
    private const string CacheKey = "locations:districts:all";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<DistrictDto>> Handle(ListDistrictsQuery request, CancellationToken cancellationToken)
    {
        var cached = await cache.GetAsync(CacheKey, cancellationToken);
        if (cached is not null)
        {
            var list = JsonSerializer.Deserialize<List<DistrictDto>>(cached, JsonOptions);
            if (list is not null)
                return list;
        }

        var items = await repo.ListDistrictsAsync(cancellationToken);
        var dtos = items.Select(d => new DistrictDto(d.Id, d.Name)).ToList();
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(dtos, JsonOptions));
        await cache.SetAsync(CacheKey, bytes, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
        }, cancellationToken);
        return dtos;
    }
}
