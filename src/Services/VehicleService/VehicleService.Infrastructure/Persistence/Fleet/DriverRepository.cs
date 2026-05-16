using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence.Fleet;

public sealed class DriverRepository(VehicleDbContext db) : IDriverRepository
{
    public Task AddAsync(Driver driver, CancellationToken cancellationToken = default) =>
        db.Drivers.AddAsync(driver, cancellationToken).AsTask();

    public Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Drivers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Driver>> ListAsync(DriverStatus? status, CancellationToken cancellationToken = default)
    {
        var q = db.Drivers.AsNoTracking().AsQueryable();
        if (status.HasValue)
            q = q.Where(x => x.Status == status.Value);
        return await q.OrderBy(x => x.FullName).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Driver>> ListAvailableAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var busyIds = await db.TripAssignments.AsNoTracking()
            .Where(x => x.TravelDate == date)
            .Select(x => x.DriverId)
            .ToListAsync(cancellationToken);

        return await db.Drivers.AsNoTracking()
            .Where(x => x.Status == DriverStatus.Active && !busyIds.Contains(x.Id))
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var driver = await db.Drivers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (driver is null)
            return false;
        db.Drivers.Remove(driver);
        return true;
    }
}
