using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Infrastructure.Persistence;

public sealed class VehicleDbContext(DbContextOptions<VehicleDbContext> options) : DbContext(options)
{
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PricingTier> PricingTiers => Set<PricingTier>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>(b =>
        {
            b.ToTable("Suppliers");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.ContractNo).HasMaxLength(100);
            b.Property(x => x.FuelAdjustmentCoefficient).HasPrecision(18, 6);
            b.HasMany(x => x.PricingTiers)
                .WithOne()
                .HasForeignKey(t => t.SupplierId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PricingTier>(b =>
        {
            b.ToTable("PricingTiers");
            b.HasKey(x => x.Id);
            b.Property(x => x.VehicleType).HasConversion<int>();
            b.Property(x => x.RatePerKmVnd).HasPrecision(18, 4);
        });
    }
}
