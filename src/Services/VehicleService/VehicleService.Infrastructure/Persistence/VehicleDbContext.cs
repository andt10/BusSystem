using Microsoft.EntityFrameworkCore;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Infrastructure.Persistence;

public sealed class VehicleDbContext(DbContextOptions<VehicleDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PricingTier> PricingTiers => Set<PricingTier>();
    public DbSet<VehicleCategory> VehicleCategories => Set<VehicleCategory>();
    public DbSet<VehicleFeature> VehicleFeatures => Set<VehicleFeature>();
    public DbSet<Vehicle> FleetVehicles => Set<Vehicle>();
    public DbSet<VehicleFeatureAssignment> VehicleFeatureAssignments => Set<VehicleFeatureAssignment>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<VehicleUsageLog> VehicleUsageLogs => Set<VehicleUsageLog>();
    public DbSet<TripAssignment> TripAssignments => Set<TripAssignment>();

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

        modelBuilder.Entity<VehicleCategory>(b =>
        {
            b.ToTable("VehicleCategories");
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).HasMaxLength(50).IsRequired();
            b.HasIndex(x => x.Code).IsUnique();
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<VehicleFeature>(b =>
        {
            b.ToTable("VehicleFeatures");
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).HasMaxLength(50).IsRequired();
            b.HasIndex(x => x.Code).IsUnique();
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<Vehicle>(b =>
        {
            b.ToTable("FleetVehicles");
            b.HasKey(x => x.Id);
            b.Property(x => x.PlateNumber).HasMaxLength(20).IsRequired();
            b.HasIndex(x => x.PlateNumber).IsUnique();
            b.Property(x => x.Status).HasConversion<int>();
            b.Property(x => x.ImagePath).HasMaxLength(500);
            b.Ignore(x => x.FeatureIds);
            b.HasOne<VehicleCategory>().WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Supplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<VehicleFeatureAssignment>(b =>
        {
            b.ToTable("VehicleFeatureAssignments");
            b.HasKey(x => new { x.VehicleId, x.FeatureId });
            b.HasOne(x => x.Vehicle).WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Feature).WithMany().HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MaintenanceRecord>(b =>
        {
            b.ToTable("MaintenanceRecords");
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).HasConversion<int>();
            b.Property(x => x.CostVnd).HasPrecision(18, 2);
            b.Property(x => x.Notes).HasMaxLength(2000);
            b.HasIndex(x => new { x.VehicleId, x.ServiceDate });
            b.HasOne<Vehicle>().WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Driver>(b =>
        {
            b.ToTable("Drivers");
            b.HasKey(x => x.Id);
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.Property(x => x.LicenseNumber).HasMaxLength(50).IsRequired();
            b.HasIndex(x => x.LicenseNumber).IsUnique();
            b.Property(x => x.Phone).HasMaxLength(30).IsRequired();
            b.Property(x => x.Status).HasConversion<int>();
        });

        modelBuilder.Entity<VehicleUsageLog>(b =>
        {
            b.ToTable("VehicleUsageLogs");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.BookingId).IsUnique();
            b.HasIndex(x => new { x.VehicleId, x.UsageDate });
            b.Property(x => x.DistanceKm).HasPrecision(18, 2);
            b.Property(x => x.Notes).HasMaxLength(1000);
            b.HasOne<Vehicle>().WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TripAssignment>(b =>
        {
            b.ToTable("TripAssignments");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.BookingId).IsUnique();
            b.HasIndex(x => new { x.DriverId, x.TravelDate });
            b.HasOne<Vehicle>().WithMany().HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Driver>().WithMany().HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await SyncVehicleFeatureAssignmentsAsync(cancellationToken);
        return await base.SaveChangesAsync(cancellationToken);
    }

    private async Task SyncVehicleFeatureAssignmentsAsync(CancellationToken cancellationToken)
    {
        var vehicles = ChangeTracker.Entries<Vehicle>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .Select(e => e.Entity)
            .ToList();

        foreach (var vehicle in vehicles)
        {
            var existing = await VehicleFeatureAssignments.Where(x => x.VehicleId == vehicle.Id).ToListAsync(cancellationToken);
            if (existing.Count > 0)
                VehicleFeatureAssignments.RemoveRange(existing);

            foreach (var featureId in vehicle.FeatureIds)
            {
                await VehicleFeatureAssignments.AddAsync(
                    new VehicleFeatureAssignment { VehicleId = vehicle.Id, FeatureId = featureId },
                    cancellationToken);
            }
        }
    }
}
