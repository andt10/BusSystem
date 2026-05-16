using Microsoft.EntityFrameworkCore;
using PricingService.Domain.FuelPrices;
using PricingService.Domain.PricingRules;

namespace PricingService.Infrastructure.Persistence;

public static class PricingDataSeeder
{
    public static readonly Guid DemoSupplierId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static async Task SeedAsync(PricingDbContext db, CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (!await db.FuelPrices.AnyAsync(cancellationToken))
        {
            db.FuelPrices.Add(FuelPrice.Create(
                new DateOnly(2026, 1, 1),
                21000m,
                "RON95",
                "PetrolimexSeed"));
        }

        if (!await db.PricingRules.AnyAsync(cancellationToken))
        {
            db.PricingRules.Add(PricingRule.Create(
                "Demo Supplier — Standard bus",
                DemoSupplierId,
                routeType: null,
                vehicleType: 0,
                minDistanceKm: null,
                maxDistanceKm: null,
                ratePerKmVnd: 12000m,
                fuelAdjustmentCoefficient: 1.05m,
                effectiveFrom: new DateOnly(2020, 1, 1),
                effectiveTo: null));

            db.PricingRules.Add(PricingRule.Create(
                "Demo Supplier — Mini bus",
                DemoSupplierId,
                routeType: null,
                vehicleType: 1,
                minDistanceKm: null,
                maxDistanceKm: null,
                ratePerKmVnd: 15000m,
                fuelAdjustmentCoefficient: 1.05m,
                effectiveFrom: new DateOnly(2020, 1, 1),
                effectiveTo: null));

            db.PricingRules.Add(PricingRule.Create(
                "Global — Daily shuttle default",
                supplierId: null,
                routeType: 0,
                vehicleType: 0,
                minDistanceKm: null,
                maxDistanceKm: null,
                ratePerKmVnd: 10000m,
                fuelAdjustmentCoefficient: 1.0m,
                effectiveFrom: new DateOnly(2020, 1, 1),
                effectiveTo: null));
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
