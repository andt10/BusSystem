using Bus.BuildingBlocks.Contracts.Enums;

namespace Bus.BuildingBlocks.Contracts.Events;

public record BookingCreatedIntegrationEvent(
    Guid BookingId,
    Guid UserId,
    Guid RouteId,
    VehicleType RequestedVehicleType,
    DateOnly TravelDate,
    int PassengerCount,
    DateTimeOffset OccurredAt);
