using System.Text.Json;
using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Events;

namespace Bus.BuildingBlocks.EventBus.Tests;

public sealed class RouteCreatedEventContractTests
{
    [Fact]
    public void RouteCreatedIntegrationEvent_round_trips_json()
    {
        var evt = new RouteCreatedIntegrationEvent(
            Guid.NewGuid(),
            "Route A",
            RouteType.Daily,
            12.5m,
            DateTimeOffset.UtcNow);

        var json = JsonSerializer.Serialize(evt);
        var restored = JsonSerializer.Deserialize<RouteCreatedIntegrationEvent>(json);

        Assert.NotNull(restored);
        Assert.Equal(evt.RouteId, restored!.RouteId);
        Assert.Equal(evt.Name, restored.Name);
    }
}
