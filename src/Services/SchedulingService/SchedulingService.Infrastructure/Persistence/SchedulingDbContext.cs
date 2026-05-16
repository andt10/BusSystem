using Microsoft.EntityFrameworkCore;
using SchedulingService.Domain;

namespace SchedulingService.Infrastructure.Persistence;

public sealed class SchedulingDbContext(DbContextOptions<SchedulingDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<TripSchedule> TripSchedules => Set<TripSchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TripSchedule>(b =>
        {
            b.ToTable("TripSchedules");
            b.HasKey(x => x.Id);
            b.Property(x => x.Notes).HasMaxLength(500);
        });
    }
}
