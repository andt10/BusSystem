using BookingService.Application.Abstractions;
using BookingService.Domain;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using MediatR;

namespace BookingService.Application.Bookings.ConfirmBooking;

public sealed class ConfirmBookingCommandHandler(
    IBookingRepository repository,
    IBookingUnitOfWork unitOfWork,
    IVehicleAvailabilityClient vehicleAvailability,
    IAuditLogger auditLogger,
    IPublishEndpoint publishEndpoint) : IRequestHandler<ConfirmBookingCommand, bool>
{
    public async Task<bool> Handle(ConfirmBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await repository.GetBookingAsync(request.BookingId, cancellationToken);
        if (booking is null)
            return false;

        var availability = await vehicleAvailability.CheckAvailabilityAsync(
            request.VehicleId,
            booking.TravelDate,
            cancellationToken);

        if (availability is null || !availability.IsAvailable)
            throw new InvalidOperationException(availability?.Reason ?? "Vehicle is not available for the requested date.");

        if (await repository.IsVehicleBookedAsync(request.VehicleId, booking.TravelDate, booking.Id, cancellationToken))
            throw new InvalidOperationException("Vehicle is already assigned to another booking on this date.");

        booking.Confirm(request.VehicleId, request.DriverId, request.TripId, request.PriceVnd);

        var bookingRequest = await repository.GetRequestAsync(booking.BookingRequestId, cancellationToken);
        bookingRequest?.MarkConfirmed();

        await auditLogger.LogAsync(
            "Booking",
            booking.Id,
            "Confirmed",
            $"Vehicle={request.VehicleId};Driver={request.DriverId}",
            cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new BookingConfirmedIntegrationEvent(
                booking.Id,
                booking.UserId,
                request.VehicleId,
                request.DriverId,
                request.TripId,
                request.PriceVnd,
                booking.TravelDate,
                DateTimeOffset.UtcNow),
            cancellationToken);

        return true;
    }
}
