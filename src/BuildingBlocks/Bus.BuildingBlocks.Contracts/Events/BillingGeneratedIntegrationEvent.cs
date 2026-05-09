namespace Bus.BuildingBlocks.Contracts.Events;

public record BillingGeneratedIntegrationEvent(
    Guid BillingPeriodId,
    int Year,
    int Month,
    decimal TotalCostVnd,
    DateTimeOffset OccurredAt);
