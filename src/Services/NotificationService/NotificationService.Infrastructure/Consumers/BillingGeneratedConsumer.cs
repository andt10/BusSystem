using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;

namespace NotificationService.Infrastructure.Consumers;

public sealed class BillingGeneratedConsumer(IEmailSender email, ILogger<BillingGeneratedConsumer> logger)
    : IConsumer<BillingGeneratedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<BillingGeneratedIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("BillingGenerated event {PeriodId}", m.BillingPeriodId);
        await email.SendAsync(
            $"Billing generated {m.Year}/{m.Month}",
            $"PeriodId={m.BillingPeriodId}, TotalVnd={m.TotalCostVnd}",
            context.CancellationToken);
    }
}
