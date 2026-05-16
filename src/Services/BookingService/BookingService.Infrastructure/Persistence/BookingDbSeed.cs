using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Persistence;

public static class BookingDbSeed
{
    public static readonly Guid DemoRouteId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid DemoUserId = Guid.Parse("11111111-1111-1111-1111-111111111101");

    public static async Task SeedAsync(BookingDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Bookings.AnyAsync(cancellationToken))
            return;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var samples = new[]
        {
            Booking.Create(DemoUserId, DemoRouteId, "Tuyến Daily Q1 → KCN", "Daily", VehicleType.StandardBus, today.AddDays(-12), 18),
            Booking.Create(DemoUserId, DemoRouteId, "Tuyến OT cuối tuần", "OT", VehicleType.MiniBus, today.AddDays(-8), 12),
            Booking.Create(DemoUserId, DemoRouteId, "Shuttle sân bay", "ShuttleBus", VehicleType.Van, today.AddDays(-3), 8),
            Booking.Create(DemoUserId, DemoRouteId, "Tuyến Daily Q7", "Daily", VehicleType.StandardBus, today.AddDays(2), 22),
            Booking.Create(DemoUserId, DemoRouteId, "Tuyến OT đêm", "OT", VehicleType.MiniBus, today.AddDays(5), 15),
            Booking.Create(DemoUserId, DemoRouteId, "Shuttle nội bộ", "ShuttleBus", VehicleType.Van, today.AddDays(-20), 10)
        };

        samples[0].Booking.Confirm(
            Guid.Parse("33333333-3333-3333-3333-333333333301"),
            null,
            "51A-12345",
            "Nguyễn Văn A",
            2_500_000m);
        samples[0].Booking.Complete();
        samples[1].Booking.Confirm(
            Guid.Parse("33333333-3333-3333-3333-333333333302"),
            null,
            "51B-67890",
            "Trần Văn B",
            1_800_000m);
        samples[1].Booking.Complete();
        samples[2].Booking.Confirm(
            Guid.Parse("33333333-3333-3333-3333-333333333303"),
            null,
            "51C-11223",
            "Lê Văn C",
            950_000m);
        samples[2].Booking.StartTrip();
        samples[3].Booking.Confirm(
            Guid.Parse("33333333-3333-3333-3333-333333333304"),
            null,
            "51D-44556",
            "Phạm Văn D",
            2_100_000m);
        samples[5].Booking.Cancel(null);

        await db.BookingRequests.AddRangeAsync(samples.Select(s => s.Request), cancellationToken);
        await db.Bookings.AddRangeAsync(samples.Select(s => s.Booking), cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
