using Bus.BuildingBlocks.Contracts.Enums;

namespace Bus.BuildingBlocks.Contracts.Events;

public record BookingConfirmedIntegrationEvent(
    Guid BookingId,
    Guid UserId,
    Guid VehicleId,
    Guid? DriverId,
    Guid? TripId,
    decimal PriceVnd,
    DateOnly TravelDate,
    DateTimeOffset OccurredAt);
