using BookingService.Application.Abstractions;
using BookingService.Domain;
using BookingService.Domain.Audit;
using BookingService.Domain.Bookings;
using BookingService.Domain.VehicleRequests;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Persistence;

public sealed class BookingDbContext(
    DbContextOptions<BookingDbContext> options,
    ICurrentUserContext currentUser) : DbContext(options), IBookingUnitOfWork
{
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingRequest> BookingRequests => Set<BookingRequest>();
    public DbSet<BookingPassenger> BookingPassengers => Set<BookingPassenger>();
    public DbSet<VehicleRequest> VehicleRequests => Set<VehicleRequest>();
    public DbSet<AuditLogEntry> AuditLogs => Set<AuditLogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookingRequest>(b =>
        {
            b.ToTable("BookingRequests");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.UserId);
        });

        modelBuilder.Entity<AuditLogEntry>(b =>
        {
            b.ToTable("AuditLogs");
            b.HasKey(x => x.Id);
            b.Property(x => x.EntityType).HasMaxLength(100).IsRequired();
            b.Property(x => x.Action).HasMaxLength(100).IsRequired();
            b.Property(x => x.Details).HasMaxLength(4000);
            b.HasIndex(x => new { x.EntityType, x.EntityId });
        });

        modelBuilder.Entity<Booking>(b =>
        {
            b.ToTable("Bookings");
            b.HasKey(x => x.Id);
            b.HasIndex(x => x.UserId);
            b.HasQueryFilter(x =>
                currentUser.IsAdmin
                || (currentUser.UserId != null && x.UserId == currentUser.UserId));
            b.HasIndex(x => new { x.VehicleId, x.TravelDate });
            b.Property(x => x.RouteName).HasMaxLength(300);
            b.Property(x => x.RouteType).HasMaxLength(32);
            b.Property(x => x.AssignedVehiclePlate).HasMaxLength(20);
            b.Property(x => x.DriverName).HasMaxLength(200);
            b.Property(x => x.PriceVnd).HasPrecision(18, 2);
            b.Property(x => x.CancellationReason).HasMaxLength(500);
            b.Property(x => x.RatingComment).HasMaxLength(1000);
            b.HasMany(x => x.Passengers)
                .WithOne()
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Navigation(x => x.Passengers).HasField("_passengers");
        });

        modelBuilder.Entity<BookingPassenger>(b =>
        {
            b.ToTable("BookingPassengers");
            b.HasKey(x => x.Id);
            b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            b.Property(x => x.Phone).HasMaxLength(30);
        });

        modelBuilder.Entity<VehicleRequest>(b =>
        {
            b.ToTable("VehicleRequests");
            b.HasKey(x => x.Id);
            b.Property(x => x.VehicleType).HasConversion<int>();
            b.Property(x => x.Status).HasConversion<int>();
            b.Property(x => x.Purpose).HasMaxLength(500).IsRequired();
            b.Property(x => x.RejectionReason).HasMaxLength(500);
            b.HasIndex(x => x.RequestedByUserId);
            b.HasIndex(x => x.Status);
            b.HasIndex(x => x.DateNeeded);
            b.HasQueryFilter(x =>
                currentUser.IsAdmin
                || (currentUser.UserId != null && x.RequestedByUserId == currentUser.UserId));
        });
    }
}
