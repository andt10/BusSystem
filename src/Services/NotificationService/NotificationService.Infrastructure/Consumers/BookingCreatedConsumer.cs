using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;

namespace NotificationService.Infrastructure.Consumers;

public sealed class BookingCreatedConsumer(IEmailSender email, ILogger<BookingCreatedConsumer> logger)
    : IConsumer<BookingCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<BookingCreatedIntegrationEvent> context)
    {
        var m = context.Message;
        logger.LogInformation("BookingCreated {BookingId}", m.BookingId);
        await email.SendAsync(
            "Booking request received",
            $"BookingId={m.BookingId}, RouteId={m.RouteId}, TravelDate={m.TravelDate}, Passengers={m.PassengerCount}",
            context.CancellationToken);
    }
}
