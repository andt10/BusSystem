namespace Bus.BuildingBlocks.Contracts.Events;

public record BookingCancelledIntegrationEvent(
    Guid BookingId,
    Guid UserId,
    string Reason,
    DateTimeOffset OccurredAt);
