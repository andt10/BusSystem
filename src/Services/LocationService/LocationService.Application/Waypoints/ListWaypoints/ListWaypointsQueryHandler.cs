using System.Text;
using System.Text.Json;
using LocationService.Domain.Locations;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;

namespace LocationService.Application.Waypoints.ListWaypoints;

public sealed class ListWaypointsQueryHandler(ILocationRepository repo, IDistributedCache cache)
    : IRequestHandler<ListWaypointsQuery, IReadOnlyList<WaypointDto>>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<WaypointDto>> Handle(ListWaypointsQuery request, CancellationToken cancellationToken)
    {
        var key = $"locations:waypoints:{request.PickupPointId}";
        var cached = await cache.GetAsync(key, cancellationToken);
        if (cached is not null)
        {
            var list = JsonSerializer.Deserialize<List<WaypointDto>>(cached, JsonOptions);
            if (list is not null)
                return list;
        }

        var items = await repo.ListWaypointsAsync(request.PickupPointId, cancellationToken);
        var dtos = items.Select(w => new WaypointDto(w.Id, w.PickupPointId, w.Latitude, w.Longitude, w.Sequence)).ToList();
        var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(dtos, JsonOptions));
        await cache.SetAsync(key, bytes, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
        }, cancellationToken);
        return dtos;
    }
}
