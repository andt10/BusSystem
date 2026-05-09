using Microsoft.EntityFrameworkCore;
using RouteService.Domain;
using RouteService.Domain.Routes;

namespace RouteService.Infrastructure.Persistence;

public sealed class RouteDbContext(DbContextOptions<RouteDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Route> Routes => Set<Route>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Route>(b =>
        {
            b.ToTable("Routes");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.RouteType).HasConversion<int>();
            b.Property(x => x.DistanceKm).HasPrecision(18, 3);
        });
    }
}
