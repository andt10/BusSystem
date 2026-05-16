namespace VehicleService.Domain.Suppliers;

public sealed class Supplier
{
    private Supplier()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string ContractNo { get; private set; } = null!;
    public decimal FuelAdjustmentCoefficient { get; private set; }
    public ICollection<PricingTier> PricingTiers { get; private set; } = new List<PricingTier>();

    public static Supplier Create(string name, string contractNo, decimal fuelAdjustmentCoefficient, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required", nameof(name));
        if (fuelAdjustmentCoefficient <= 0)
            throw new ArgumentOutOfRangeException(nameof(fuelAdjustmentCoefficient));

        return new Supplier
        {
            Id = id ?? Guid.NewGuid(),
            Name = name.Trim(),
            ContractNo = (contractNo ?? string.Empty).Trim(),
            FuelAdjustmentCoefficient = fuelAdjustmentCoefficient,
            PricingTiers = new List<PricingTier>()
        };
    }

    public void Update(string name, string contractNo, decimal fuelAdjustmentCoefficient)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required", nameof(name));
        if (fuelAdjustmentCoefficient <= 0)
            throw new ArgumentOutOfRangeException(nameof(fuelAdjustmentCoefficient));

        Name = name.Trim();
        ContractNo = (contractNo ?? string.Empty).Trim();
        FuelAdjustmentCoefficient = fuelAdjustmentCoefficient;
    }

    public void AddTier(VehicleType vehicleType, decimal ratePerKmVnd, DateOnly effectiveFrom, DateOnly? effectiveTo, Guid? tierId = null)
    {
        PricingTiers.Add(PricingTier.Create(Id, vehicleType, ratePerKmVnd, effectiveFrom, effectiveTo, tierId));
    }
}
