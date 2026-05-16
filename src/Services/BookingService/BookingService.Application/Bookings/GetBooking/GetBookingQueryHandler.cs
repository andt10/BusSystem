using BookingService.Domain;
using MediatR;

namespace BookingService.Application.Bookings.GetBooking;

public sealed class GetBookingQueryHandler(IBookingRepository repository) : IRequestHandler<GetBookingQuery, BookingDto?>
{
    public async Task<BookingDto?> Handle(GetBookingQuery request, CancellationToken cancellationToken)
    {
        var booking = await repository.GetBookingAsync(request.BookingId, cancellationToken);
        if (booking is null)
            return null;
        if (request.UserId.HasValue && booking.UserId != request.UserId.Value)
            return null;

        return BookingMappings.ToDto(booking);
    }
}
