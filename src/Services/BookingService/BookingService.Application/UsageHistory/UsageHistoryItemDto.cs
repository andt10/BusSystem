using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;

namespace BookingService.Application.UsageHistory;

public sealed record UsageHistoryItemDto(
    Guid Id,
    DateOnly TripDate,
    string RouteName,
    string RouteType,
    BookingStatus Status,
    VehicleType RequestedVehicleType,
    string? AssignedVehiclePlate,
    string? DriverName,
    int PassengerCount,
    decimal? PriceVnd,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt);
