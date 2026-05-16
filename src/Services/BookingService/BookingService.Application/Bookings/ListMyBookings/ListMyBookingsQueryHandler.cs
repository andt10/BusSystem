using BookingService.Domain;
using MediatR;

namespace BookingService.Application.Bookings.ListMyBookings;

public sealed class ListMyBookingsQueryHandler(IBookingRepository repository)
    : IRequestHandler<ListMyBookingsQuery, IReadOnlyList<BookingDto>>
{
    public async Task<IReadOnlyList<BookingDto>> Handle(ListMyBookingsQuery request, CancellationToken cancellationToken)
    {
        var bookings = await repository.ListByUserAsync(request.UserId, cancellationToken);
        return bookings.Select(BookingMappings.ToDto).ToList();
    }
}
