namespace PricingService.Domain.PricingRules;

public sealed class PricingRule
{
    private PricingRule()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public Guid? SupplierId { get; private set; }
    public int? RouteType { get; private set; }
    public int VehicleType { get; private set; }
    public decimal? MinDistanceKm { get; private set; }
    public decimal? MaxDistanceKm { get; private set; }
    public decimal RatePerKmVnd { get; private set; }
    public decimal FuelAdjustmentCoefficient { get; private set; }
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }

    public static PricingRule Create(
        string name,
        Guid? supplierId,
        int? routeType,
        int vehicleType,
        decimal? minDistanceKm,
        decimal? maxDistanceKm,
        decimal ratePerKmVnd,
        decimal fuelAdjustmentCoefficient,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        Guid? id = null)
    {
        if (ratePerKmVnd < 0 || fuelAdjustmentCoefficient <= 0)
            throw new ArgumentOutOfRangeException();

        return new PricingRule
        {
            Id = id ?? Guid.NewGuid(),
            Name = string.IsNullOrWhiteSpace(name) ? "Rule" : name.Trim(),
            SupplierId = supplierId,
            RouteType = routeType,
            VehicleType = vehicleType,
            MinDistanceKm = minDistanceKm,
            MaxDistanceKm = maxDistanceKm,
            RatePerKmVnd = ratePerKmVnd,
            FuelAdjustmentCoefficient = fuelAdjustmentCoefficient,
            EffectiveFrom = effectiveFrom,
            EffectiveTo = effectiveTo
        };
    }

    public bool IsEffectiveOn(DateOnly date) =>
        date >= EffectiveFrom && (EffectiveTo is null || date <= EffectiveTo);

    public bool MatchesDistance(decimal distanceKm)
    {
        if (MinDistanceKm is not null && distanceKm < MinDistanceKm)
            return false;
        if (MaxDistanceKm is not null && distanceKm > MaxDistanceKm)
            return false;
        return true;
    }

    public void Update(
        string name,
        Guid? supplierId,
        int? routeType,
        int vehicleType,
        decimal? minDistanceKm,
        decimal? maxDistanceKm,
        decimal ratePerKmVnd,
        decimal fuelAdjustmentCoefficient,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        if (ratePerKmVnd < 0 || fuelAdjustmentCoefficient <= 0)
            throw new ArgumentOutOfRangeException();

        Name = string.IsNullOrWhiteSpace(name) ? "Rule" : name.Trim();
        SupplierId = supplierId;
        RouteType = routeType;
        VehicleType = vehicleType;
        MinDistanceKm = minDistanceKm;
        MaxDistanceKm = maxDistanceKm;
        RatePerKmVnd = ratePerKmVnd;
        FuelAdjustmentCoefficient = fuelAdjustmentCoefficient;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
    }
}
