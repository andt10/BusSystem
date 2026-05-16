namespace Bus.BuildingBlocks.Contracts.Events;

public record BookingCompletedIntegrationEvent(
    Guid BookingId,
    Guid VehicleId,
    Guid? DriverId,
    DateOnly TravelDate,
    decimal DistanceKm,
    string? Notes,
    DateTimeOffset OccurredAt);
