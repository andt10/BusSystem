using Bus.BuildingBlocks.Contracts.Enums;

namespace Bus.BuildingBlocks.Contracts.Events;

public record RouteCreatedIntegrationEvent(
    Guid RouteId,
    string Name,
    RouteType RouteType,
    decimal DistanceKm,
    DateTimeOffset OccurredAt);
