using MediatR;

namespace BookingService.Application.Bookings.ConfirmBooking;

public sealed record ConfirmBookingCommand(
    Guid BookingId,
    Guid VehicleId,
    Guid? DriverId,
    Guid? TripId,
    decimal PriceVnd) : IRequest<bool>;
