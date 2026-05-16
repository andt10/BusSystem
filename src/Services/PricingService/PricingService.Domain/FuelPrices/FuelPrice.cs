namespace PricingService.Domain.FuelPrices;

public sealed class FuelPrice
{
    private FuelPrice()
    {
    }

    public Guid Id { get; private set; }
    public DateOnly Date { get; private set; }
    public decimal PricePerLiter { get; private set; }
    public string FuelType { get; private set; } = null!;
    public string Source { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }

    public static FuelPrice Create(DateOnly date, decimal pricePerLiter, string fuelType, string source, Guid? id = null)
    {
        if (pricePerLiter <= 0)
            throw new ArgumentOutOfRangeException(nameof(pricePerLiter));

        return new FuelPrice
        {
            Id = id ?? Guid.NewGuid(),
            Date = date,
            PricePerLiter = pricePerLiter,
            FuelType = string.IsNullOrWhiteSpace(fuelType) ? "RON95" : fuelType.Trim(),
            Source = string.IsNullOrWhiteSpace(source) ? "Manual" : source.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
