using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace SchedulingService.Infrastructure.Consumers;

public sealed class VehicleStatusChangedConsumer(ILogger<VehicleStatusChangedConsumer> logger)
    : IConsumer<VehicleStatusChangedIntegrationEvent>
{
    public Task Consume(ConsumeContext<VehicleStatusChangedIntegrationEvent> context)
    {
        var evt = context.Message;
        logger.LogInformation(
            "Vehicle {VehicleId} ({Plate}) status changed to {Status} at {OccurredAt}",
            evt.VehicleId,
            evt.PlateNumber,
            evt.Status,
            evt.OccurredAt);
        return Task.CompletedTask;
    }
}
