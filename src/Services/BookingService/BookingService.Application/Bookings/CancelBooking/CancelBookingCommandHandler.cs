using BookingService.Application.Abstractions;
using BookingService.Domain;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using MediatR;

namespace BookingService.Application.Bookings.CancelBooking;

public sealed class CancelBookingCommandHandler(
    IBookingRepository repository,
    IBookingUnitOfWork unitOfWork,
    IAuditLogger auditLogger,
    IPublishEndpoint publishEndpoint) : IRequestHandler<CancelBookingCommand, bool>
{
    public async Task<bool> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await repository.GetBookingAsync(request.BookingId, cancellationToken);
        if (booking is null || booking.UserId != request.UserId)
            return false;

        booking.Cancel(request.Reason);

        var bookingRequest = await repository.GetRequestAsync(booking.BookingRequestId, cancellationToken);
        bookingRequest?.MarkCancelled();

        await auditLogger.LogAsync("Booking", booking.Id, "Cancelled", request.Reason, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new BookingCancelledIntegrationEvent(
                booking.Id,
                booking.UserId,
                request.Reason ?? "Cancelled by user",
                DateTimeOffset.UtcNow),
            cancellationToken);

        return true;
    }
}
