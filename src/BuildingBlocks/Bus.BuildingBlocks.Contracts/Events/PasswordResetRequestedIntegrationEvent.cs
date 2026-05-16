namespace Bus.BuildingBlocks.Contracts.Events;

public record PasswordResetRequestedIntegrationEvent(
    string Email,
    string ResetUrl,
    DateTimeOffset OccurredAt);
