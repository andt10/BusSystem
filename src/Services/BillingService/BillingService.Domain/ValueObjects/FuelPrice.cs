namespace BillingService.Domain.ValueObjects;

public readonly record struct FuelPrice(
    DateOnly Date,
    decimal PricePerLiter,
    string FuelType,
    string Source);
