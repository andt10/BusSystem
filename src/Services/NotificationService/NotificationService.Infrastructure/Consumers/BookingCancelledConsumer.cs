using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;

namespace NotificationService.Infrastructure.Consumers;

public sealed class BookingCancelledConsumer(IEmailSender email, ILogger<BookingCancelledConsumer> logger)
    : IConsumer<BookingCancelledIntegrationEvent>
{
    public async Task Consume(ConsumeContext<BookingCancelledIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("BookingCancelled {BookingId}", m.BookingId);
        await email.SendAsync(
            "Booking cancelled",
            $"BookingId={m.BookingId}, Reason={m.Reason}",
            context.CancellationToken);
    }
}
