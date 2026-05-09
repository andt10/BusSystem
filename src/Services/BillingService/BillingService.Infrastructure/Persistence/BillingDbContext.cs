using BillingService.Domain;
using BillingService.Domain.Billing;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence;

public sealed class BillingDbContext(DbContextOptions<BillingDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<BillingPeriod> BillingPeriods => Set<BillingPeriod>();
    public DbSet<BillingLine> BillingLines => Set<BillingLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BillingPeriod>(b =>
        {
            b.ToTable("BillingPeriods");
            b.HasKey(x => x.Id);
            b.Property(x => x.Status).HasConversion<int>();
            b.Property(x => x.TotalCostVnd).HasPrecision(18, 2);
            b.Property(x => x.FuelPricePerLiter).HasPrecision(18, 4);
            b.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(l => l.BillingPeriodId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<BillingLine>(b =>
        {
            b.ToTable("BillingLines");
            b.HasKey(x => x.Id);
            b.Property(x => x.RouteType).HasConversion<int>();
            b.Property(x => x.DistanceKm).HasPrecision(18, 3);
            b.Property(x => x.SupplierRatePerKmVnd).HasPrecision(18, 4);
            b.Property(x => x.FuelAdjustmentCoefficient).HasPrecision(18, 6);
            b.Property(x => x.LineCostVnd).HasPrecision(18, 2);
        });
    }
}
