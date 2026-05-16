using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Consumers;

public sealed class BookingCompletedConsumer(
    IVehicleUsageLogRepository usageLogs,
    IVehicleRepository vehicles,
    IUnitOfWork unitOfWork,
    ILogger<BookingCompletedConsumer> logger) : IConsumer<BookingCompletedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<BookingCompletedIntegrationEvent> context)
    {
        var message = context.Message;
        if (await usageLogs.ExistsForBookingAsync(message.BookingId, context.CancellationToken))
        {
            logger.LogInformation("Usage log already exists for booking {BookingId}", message.BookingId);
            return;
        }

        if (!await vehicles.ExistsAsync(message.VehicleId, context.CancellationToken))
        {
            logger.LogWarning("Vehicle {VehicleId} not found for booking {BookingId}", message.VehicleId, message.BookingId);
            return;
        }

        var log = VehicleUsageLog.Create(
            message.VehicleId,
            message.BookingId,
            message.TravelDate,
            message.DistanceKm,
            message.DriverId,
            message.Notes);

        await usageLogs.AddAsync(log, context.CancellationToken);
        await unitOfWork.SaveChangesAsync(context.CancellationToken);
        logger.LogInformation("Created usage log for booking {BookingId}", message.BookingId);
    }
}
