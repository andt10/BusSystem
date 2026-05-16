using Microsoft.EntityFrameworkCore;
using PricingService.Domain;
using PricingService.Domain.FuelPrices;
using PricingService.Domain.PricingRules;

namespace PricingService.Infrastructure.Persistence;

public sealed class PricingDbContext(DbContextOptions<PricingDbContext> options)
    : DbContext(options), IPricingUnitOfWork
{
    public DbSet<FuelPrice> FuelPrices => Set<FuelPrice>();
    public DbSet<PricingRule> PricingRules => Set<PricingRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FuelPrice>(b =>
        {
            b.ToTable("FuelPrices");
            b.HasKey(x => x.Id);
            b.Property(x => x.PricePerLiter).HasPrecision(18, 4);
            b.Property(x => x.FuelType).HasMaxLength(32);
            b.Property(x => x.Source).HasMaxLength(128);
            b.HasIndex(x => x.Date);
        });

        modelBuilder.Entity<PricingRule>(b =>
        {
            b.ToTable("PricingRules");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(128);
            b.Property(x => x.RatePerKmVnd).HasPrecision(18, 2);
            b.Property(x => x.FuelAdjustmentCoefficient).HasPrecision(18, 6);
            b.Property(x => x.MinDistanceKm).HasPrecision(18, 2);
            b.Property(x => x.MaxDistanceKm).HasPrecision(18, 2);
            b.HasIndex(x => new { x.SupplierId, x.VehicleType, x.EffectiveFrom });
        });
    }
}
