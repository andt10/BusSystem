using MediatR;

namespace BookingService.Application.Bookings.AssignBooking;

public sealed record AssignBookingCommand(
    Guid BookingId,
    Guid VehicleId,
    Guid DriverId,
    Guid? TripId,
    decimal PriceVnd,
    DateTimeOffset? ActualDepartureAt) : IRequest<bool>;
