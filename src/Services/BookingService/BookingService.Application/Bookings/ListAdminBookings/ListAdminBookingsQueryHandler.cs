using BookingService.Domain;
using MediatR;

namespace BookingService.Application.Bookings.ListAdminBookings;

public sealed class ListAdminBookingsQueryHandler(IBookingRepository repository)
    : IRequestHandler<ListAdminBookingsQuery, IReadOnlyList<BookingDto>>
{
    public async Task<IReadOnlyList<BookingDto>> Handle(ListAdminBookingsQuery request, CancellationToken cancellationToken)
    {
        var bookings = await repository.ListAdminAsync(request.Status, request.FromDate, request.ToDate, cancellationToken);
        return bookings.Select(BookingMappings.ToDto).ToList();
    }
}
