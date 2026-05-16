using MediatR;

namespace BookingService.Application.Bookings.CompleteBooking;

public sealed record CompleteBookingCommand(Guid BookingId) : IRequest<bool>;
