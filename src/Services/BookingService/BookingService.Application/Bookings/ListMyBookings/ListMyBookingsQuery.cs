using BookingService.Application.Bookings;
using MediatR;

namespace BookingService.Application.Bookings.ListMyBookings;

public sealed record ListMyBookingsQuery(Guid UserId) : IRequest<IReadOnlyList<BookingDto>>;
