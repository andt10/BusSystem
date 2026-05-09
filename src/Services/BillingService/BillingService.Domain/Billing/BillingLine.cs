using BillingService.Domain.ValueObjects;

namespace BillingService.Domain.Billing;

public sealed class BillingLine
{
    private BillingLine()
    {
    }

    public Guid Id { get; private set; }
    public Guid BillingPeriodId { get; private set; }
    public Guid RouteId { get; private set; }
    public Guid VehicleId { get; private set; }
    public DateOnly TripDate { get; private set; }
    public RouteType RouteType { get; private set; }
    public decimal DistanceKm { get; private set; }
    public decimal SupplierRatePerKmVnd { get; private set; }
    public decimal FuelAdjustmentCoefficient { get; private set; }
    public decimal LineCostVnd { get; private set; }

    public static BillingLine Create(
        Guid billingPeriodId,
        Guid routeId,
        Guid vehicleId,
        DateOnly tripDate,
        RouteType routeType,
        decimal distanceKm,
        decimal supplierRatePerKmVnd,
        decimal fuelAdjustmentCoefficient)
    {
        if (distanceKm < 0 || supplierRatePerKmVnd < 0 || fuelAdjustmentCoefficient <= 0)
            throw new ArgumentOutOfRangeException();

        var raw = distanceKm * supplierRatePerKmVnd * fuelAdjustmentCoefficient;
        var lineCost = new Money(raw, "VND").Round();

        return new BillingLine
        {
            Id = Guid.NewGuid(),
            BillingPeriodId = billingPeriodId,
            RouteId = routeId,
            VehicleId = vehicleId,
            TripDate = tripDate,
            RouteType = routeType,
            DistanceKm = distanceKm,
            SupplierRatePerKmVnd = supplierRatePerKmVnd,
            FuelAdjustmentCoefficient = fuelAdjustmentCoefficient,
            LineCostVnd = lineCost.Amount
        };
    }
}
