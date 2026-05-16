using BookingService.Application.Bookings;
using MediatR;

namespace BookingService.Application.Bookings.GetBooking;

public sealed record GetBookingQuery(Guid BookingId, Guid? UserId) : IRequest<BookingDto?>;
