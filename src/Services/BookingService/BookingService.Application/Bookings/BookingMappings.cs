using BookingService.Domain.Bookings;

namespace BookingService.Application.Bookings;

internal static class BookingMappings
{
    public static BookingDto ToDto(Booking booking) =>
        new(
            booking.Id,
            booking.BookingRequestId,
            booking.UserId,
            booking.RouteId,
            booking.RequestedVehicleType,
            booking.TravelDate,
            booking.PassengerCount,
            booking.Status,
            booking.VehicleId,
            booking.DriverId,
            booking.TripId,
            booking.PriceVnd,
            booking.CreatedAt,
            booking.ConfirmedAt,
            booking.CompletedAt,
            booking.CancelledAt,
            booking.CancellationReason,
            booking.RatingStars,
            booking.RatingComment,
            booking.Passengers.Select(p => new BookingPassengerDto(p.Id, p.FullName, p.Phone)).ToList());
}
