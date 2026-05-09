using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using SchedulingService.Application.Abstractions;

namespace SchedulingService.Application;

public sealed class TripSchedulePublisher(IPublishEndpoint publish, ILogger<TripSchedulePublisher> logger) : ITripSchedulePublisher
{
    public Task PublishStubTripAsync()
    {
        var evt = new TripScheduledIntegrationEvent(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.UtcNow),
            "OT/ShuttleStub",
            DateTimeOffset.UtcNow);
        logger.LogInformation("Publishing stub trip schedule {TripId}", evt.TripId);
        return publish.Publish(evt, CancellationToken.None);
    }
}
