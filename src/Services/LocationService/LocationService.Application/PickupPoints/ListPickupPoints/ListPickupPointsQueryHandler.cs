using System.Text;
using System.Text.Json;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.PickupPoints.ListPickupPoints;

public sealed class ListPickupPointsQueryHandler(ILocationRepository repo, IDistributedCache cache)
    : IRequestHandler<ListPickupPointsQuery, IReadOnlyList<PickupPointDto>>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<PickupPointDto>> Handle(ListPickupPointsQuery request, CancellationToken cancellationToken)
    {
        var key = $"locations:pickups:{request.DistrictId?.ToString() ?? "null"}";
        var cached = await cache.GetAsync(key, cancellationToken);
        if (cached is not null)
        {
            var list = JsonSerializer.Deserialize<List<PickupPointDto>>(cached, JsonOptions);
            if (list is not null)
                return list;
        }

        var items = await repo.ListPickupPointsAsync(request.DistrictId, cancellationToken);
        var dtos = items.Select(p => new PickupPointDto(p.Id, p.DistrictId, p.Name)).ToList();
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(dtos, JsonOptions));
        await cache.SetAsync(key, bytes, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
        }, cancellationToken);
        return dtos;
    }
}
