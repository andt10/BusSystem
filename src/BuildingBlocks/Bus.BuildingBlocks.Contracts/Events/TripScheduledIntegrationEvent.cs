namespace Bus.BuildingBlocks.Contracts.Events;

public record TripScheduledIntegrationEvent(
    Guid TripId,
    Guid RouteId,
    DateOnly TripDate,
    string Kind,
    DateTimeOffset OccurredAt);
