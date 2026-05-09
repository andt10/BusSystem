using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;

namespace NotificationService.Infrastructure.Consumers;

public sealed class RouteCreatedConsumer(IEmailSender email, ILogger<RouteCreatedConsumer> logger) : IConsumer<RouteCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<RouteCreatedIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("RouteCreated event {RouteId}", m.RouteId);
        await email.SendAsync(
            $"Route created: {m.Name}",
            $"RouteId={m.RouteId}, Type={m.RouteType}, DistanceKm={m.DistanceKm}",
            context.CancellationToken);
    }
}
