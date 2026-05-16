using BookingService.Domain;
using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using MediatR;

namespace BookingService.Application.Bookings.CompleteBooking;

public sealed class CompleteBookingCommandHandler(
    IBookingRepository repository,
    IBookingUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint) : IRequestHandler<CompleteBookingCommand, bool>
{
    public async Task<bool> Handle(CompleteBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await repository.GetBookingAsync(request.BookingId, cancellationToken);
        if (booking is null)
            return false;

        booking.Complete();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (booking.VehicleId.HasValue)
        {
            await publishEndpoint.Publish(
                new BookingCompletedIntegrationEvent(
                    booking.Id,
                    booking.VehicleId.Value,
                    booking.DriverId,
                    booking.TravelDate,
                    0m,
                    null,
                    DateTimeOffset.UtcNow),
                cancellationToken);
        }

        return true;
    }
}
