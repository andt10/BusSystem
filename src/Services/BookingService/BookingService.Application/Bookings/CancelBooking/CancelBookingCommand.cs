using MediatR;

namespace BookingService.Application.Bookings.CancelBooking;

public sealed record CancelBookingCommand(Guid BookingId, Guid UserId, string? Reason) : IRequest<bool>;
