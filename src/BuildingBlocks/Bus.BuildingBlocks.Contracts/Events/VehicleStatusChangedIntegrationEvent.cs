using Bus.BuildingBlocks.Contracts.Enums;

namespace Bus.BuildingBlocks.Contracts.Events;

public record VehicleStatusChangedIntegrationEvent(
    Guid VehicleId,
    string PlateNumber,
    VehicleFleetStatus Status,
    DateTimeOffset OccurredAt);
