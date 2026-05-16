using BookingService.Domain;
using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Persistence;

public sealed class BookingRepository(BookingDbContext db) : IBookingRepository
{
    public Task AddRequestAsync(BookingRequest request, CancellationToken cancellationToken = default)
    {
        db.BookingRequests.Add(request);
        return Task.CompletedTask;
    }

    public Task AddBookingAsync(Booking booking, CancellationToken cancellationToken = default) =>
        db.Bookings.AddAsync(booking, cancellationToken).AsTask();

    public Task<Booking?> GetBookingAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Bookings
            .Include(b => b.Passengers)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<BookingRequest?> GetRequestAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.BookingRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Booking>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await db.Bookings
            .Include(b => b.Passengers)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Booking>> ListAdminAsync(
        BookingStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default)
    {
        var q = db.Bookings.Include(b => b.Passengers).AsQueryable();
        if (status.HasValue)
            q = q.Where(b => b.Status == status.Value);
        if (fromDate.HasValue)
            q = q.Where(b => b.TravelDate >= fromDate.Value);
        if (toDate.HasValue)
            q = q.Where(b => b.TravelDate <= toDate.Value);

        return await q.OrderByDescending(b => b.TravelDate).ThenByDescending(b => b.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> ListUsageHistoryAsync(
        Guid userId,
        int? year,
        int? month,
        BookingStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = db.Bookings.AsNoTracking().Include(b => b.Passengers).Where(b => b.UserId == userId);

        if (year is > 0)
        {
            query = query.Where(b => b.TravelDate.Year == year.Value);
            if (month is >= 1 and <= 12)
                query = query.Where(b => b.TravelDate.Month == month.Value);
        }

        if (status.HasValue)
            query = query.Where(b => b.Status == status.Value);

        return await query.OrderByDescending(b => b.TravelDate).ToListAsync(cancellationToken);
    }

    public Task<bool> IsVehicleBookedAsync(
        Guid vehicleId,
        DateOnly date,
        Guid? excludeBookingId,
        CancellationToken cancellationToken = default)
    {
        var activeStatuses = new[] { BookingStatus.Confirmed, BookingStatus.InProgress };
        var q = db.Bookings.Where(b =>
            b.VehicleId == vehicleId &&
            b.TravelDate == date &&
            activeStatuses.Contains(b.Status));

        if (excludeBookingId.HasValue)
            q = q.Where(b => b.Id != excludeBookingId.Value);

        return q.AnyAsync(cancellationToken);
    }
}
