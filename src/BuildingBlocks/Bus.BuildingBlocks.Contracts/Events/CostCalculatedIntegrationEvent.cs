namespace Bus.BuildingBlocks.Contracts.Events;

public record CostCalculatedIntegrationEvent(
    Guid BillingPeriodId,
    int Year,
    int Month,
    decimal TotalCostVnd,
    DateTimeOffset OccurredAt);
