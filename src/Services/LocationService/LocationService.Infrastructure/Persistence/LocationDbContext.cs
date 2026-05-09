using LocationService.Domain;
using LocationService.Domain.Locations;
using Microsoft.EntityFrameworkCore;

namespace LocationService.Infrastructure.Persistence;

public sealed class LocationDbContext(DbContextOptions<LocationDbContext> options) : DbContext(options), ILocationUnitOfWork
{
    public DbSet<District> Districts => Set<District>();
    public DbSet<PickupPoint> PickupPoints => Set<PickupPoint>();
    public DbSet<Waypoint> Waypoints => Set<Waypoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<District>(b =>
        {
            b.ToTable("Districts");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<PickupPoint>(b =>
        {
            b.ToTable("PickupPoints");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.HasIndex(x => x.DistrictId);
        });

        modelBuilder.Entity<Waypoint>(b =>
        {
            b.ToTable("Waypoints");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.PickupPointId);
        });
    }
}
