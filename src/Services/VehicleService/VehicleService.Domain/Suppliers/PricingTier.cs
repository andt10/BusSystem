namespace VehicleService.Domain.Suppliers;

public sealed class PricingTier
{
    private PricingTier()
    {
    }

    public Guid Id { get; private set; }
    public Guid SupplierId { get; private set; }
    public VehicleType VehicleType { get; private set; }
    public decimal RatePerKmVnd { get; private set; }
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }

    public static PricingTier Create(
        Guid supplierId,
        VehicleType vehicleType,
        decimal ratePerKmVnd,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        Guid? id = null)
    {
        if (ratePerKmVnd < 0)
            throw new ArgumentOutOfRangeException(nameof(ratePerKmVnd));

        return new PricingTier
        {
            Id = id ?? Guid.NewGuid(),
            SupplierId = supplierId,
            VehicleType = vehicleType,
            RatePerKmVnd = ratePerKmVnd,
            EffectiveFrom = effectiveFrom,
            EffectiveTo = effectiveTo
        };
    }

    public bool IsEffectiveOn(DateOnly date) =>
        date >= EffectiveFrom && (EffectiveTo is null || date <= EffectiveTo);

    public void Update(VehicleType vehicleType, decimal ratePerKmVnd, DateOnly effectiveFrom, DateOnly? effectiveTo)
    {
        if (ratePerKmVnd < 0)
            throw new ArgumentOutOfRangeException(nameof(ratePerKmVnd));

        VehicleType = vehicleType;
        RatePerKmVnd = ratePerKmVnd;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
    }
}
