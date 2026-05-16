using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;

namespace NotificationService.Infrastructure.Consumers;

public sealed class BookingConfirmedConsumer(IEmailSender email, ILogger<BookingConfirmedConsumer> logger)
    : IConsumer<BookingConfirmedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<BookingConfirmedIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("BookingConfirmed {BookingId}", m.BookingId);
        await email.SendAsync(
            "Booking confirmed",
            $"BookingId={m.BookingId}, VehicleId={m.VehicleId}, TravelDate={m.TravelDate}, PriceVnd={m.PriceVnd}",
            context.CancellationToken);
    }
}
