namespace Bus.BuildingBlocks.Contracts.Events;

public record NotificationSentIntegrationEvent(
    string Channel,
    string Subject,
    DateTimeOffset OccurredAt);
