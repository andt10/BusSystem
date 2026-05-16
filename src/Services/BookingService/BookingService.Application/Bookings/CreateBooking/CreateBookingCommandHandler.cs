using BookingService.Domain;
using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using MediatR;

namespace BookingService.Application.Bookings.CreateBooking;

public sealed class CreateBookingCommandHandler(
    IBookingRepository repository,
    IBookingUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint) : IRequestHandler<CreateBookingCommand, Guid>
{
    public async Task<Guid> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingRequest = BookingRequest.Create(
            request.UserId,
            request.RouteId,
            request.RequestedVehicleType,
            request.TravelDate,
            request.PassengerCount);

        var passengers = request.Passengers.Select(p => (p.FullName, p.Phone));
        var booking = Booking.CreateFromRequest(bookingRequest, passengers);

        await repository.AddRequestAsync(bookingRequest, cancellationToken);
        await repository.AddBookingAsync(booking, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new BookingCreatedIntegrationEvent(
                booking.Id,
                booking.UserId,
                booking.RouteId,
                booking.RequestedVehicleType,
                booking.TravelDate,
                booking.PassengerCount,
                DateTimeOffset.UtcNow),
            cancellationToken);

        return booking.Id;
    }
}
