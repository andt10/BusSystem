using Bus.BuildingBlocks.Contracts.Enums;

namespace BookingService.Application.Bookings;

public sealed record BookingPassengerDto(Guid Id, string FullName, string? Phone);

public sealed record BookingDto(
    Guid Id,
    Guid BookingRequestId,
    Guid UserId,
    Guid RouteId,
    VehicleType RequestedVehicleType,
    DateOnly TravelDate,
    int PassengerCount,
    BookingStatus Status,
    Guid? VehicleId,
    Guid? DriverId,
    Guid? TripId,
    decimal? PriceVnd,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ConfirmedAt,
    DateTimeOffset? CompletedAt,
    DateTimeOffset? CancelledAt,
    string? CancellationReason,
    int? RatingStars,
    string? RatingComment,
    IReadOnlyList<BookingPassengerDto> Passengers);
