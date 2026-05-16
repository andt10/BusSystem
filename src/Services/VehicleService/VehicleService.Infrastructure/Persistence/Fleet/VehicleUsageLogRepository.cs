using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence.Fleet;

public sealed class VehicleUsageLogRepository(VehicleDbContext db) : IVehicleUsageLogRepository
{
    public Task AddAsync(VehicleUsageLog log, CancellationToken cancellationToken = default) =>
        db.VehicleUsageLogs.AddAsync(log, cancellationToken).AsTask();

    public Task<bool> ExistsForBookingAsync(Guid bookingId, CancellationToken cancellationToken = default) =>
        db.VehicleUsageLogs.AnyAsync(x => x.BookingId == bookingId, cancellationToken);

    public async Task<IReadOnlyList<VehicleUsageLog>> ListByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default) =>
        await db.VehicleUsageLogs.AsNoTracking()
            .Where(x => x.VehicleId == vehicleId)
            .OrderByDescending(x => x.UsageDate)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<VehicleUsageLog>> ListAllAsync(
        Guid? vehicleId,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default)
    {
        var q = db.VehicleUsageLogs.AsNoTracking().AsQueryable();
        if (vehicleId.HasValue)
            q = q.Where(x => x.VehicleId == vehicleId.Value);
        if (fromDate.HasValue)
            q = q.Where(x => x.UsageDate >= fromDate.Value);
        if (toDate.HasValue)
            q = q.Where(x => x.UsageDate <= toDate.Value);

        return await q.OrderByDescending(x => x.UsageDate).ThenByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<VehicleUsageSummary>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var grouped = await db.VehicleUsageLogs.AsNoTracking()
            .GroupBy(x => x.VehicleId)
            .Select(g => new
            {
                VehicleId = g.Key,
                TripCount = g.Count(),
                TotalDistanceKm = g.Sum(x => x.DistanceKm)
            })
            .ToListAsync(cancellationToken);

        var vehicles = await db.FleetVehicles.AsNoTracking()
            .Where(v => grouped.Select(g => g.VehicleId).Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, v => v.PlateNumber, cancellationToken);

        return grouped
            .Select(g => new VehicleUsageSummary(
                g.VehicleId,
                vehicles.GetValueOrDefault(g.VehicleId, g.VehicleId.ToString()),
                g.TripCount,
                g.TotalDistanceKm))
            .OrderBy(x => x.PlateNumber)
            .ToList();
    }
}
