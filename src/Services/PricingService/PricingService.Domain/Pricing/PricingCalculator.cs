namespace PricingService.Domain.Pricing;

public static class PricingCalculator
{
    public static decimal CalculateEstimatedCostVnd(decimal distanceKm, decimal ratePerKmVnd, decimal fuelAdjustmentCoefficient)
    {
        if (distanceKm < 0 || ratePerKmVnd < 0 || fuelAdjustmentCoefficient <= 0)
            throw new ArgumentOutOfRangeException();

        var raw = distanceKm * ratePerKmVnd * fuelAdjustmentCoefficient;
        return decimal.Round(raw, 0, MidpointRounding.AwayFromZero);
    }
}
