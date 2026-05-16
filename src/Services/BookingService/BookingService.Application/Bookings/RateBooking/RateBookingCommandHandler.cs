using BookingService.Domain;
using MediatR;

namespace BookingService.Application.Bookings.RateBooking;

public sealed class RateBookingCommandHandler(IBookingRepository repository, IBookingUnitOfWork unitOfWork)
    : IRequestHandler<RateBookingCommand, bool>
{
    public async Task<bool> Handle(RateBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await repository.GetBookingAsync(request.BookingId, cancellationToken);
        if (booking is null || booking.UserId != request.UserId)
            return false;

        try
        {
            booking.Rate(request.Stars, request.Comment);
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
