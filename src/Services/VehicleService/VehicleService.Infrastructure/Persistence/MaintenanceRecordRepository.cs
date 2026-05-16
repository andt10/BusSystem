using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence;

public sealed class MaintenanceRecordRepository(VehicleDbContext db) : IMaintenanceRecordRepository
{
    public async Task AddAsync(MaintenanceRecord record, CancellationToken cancellationToken = default) =>
        await db.MaintenanceRecords.AddAsync(record, cancellationToken);

    public Task<MaintenanceRecord?> GetByIdAsync(Guid vehicleId, Guid recordId, CancellationToken cancellationToken = default) =>
        db.MaintenanceRecords.FirstOrDefaultAsync(
            r => r.VehicleId == vehicleId && r.Id == recordId,
            cancellationToken);

    public async Task<IReadOnlyList<MaintenanceRecord>> ListByVehicleAsync(
        Guid vehicleId,
        CancellationToken cancellationToken = default) =>
        await db.MaintenanceRecords
            .AsNoTracking()
            .Where(r => r.VehicleId == vehicleId)
            .OrderByDescending(r => r.ServiceDate)
            .ThenByDescending(r => r.Id)
            .ToListAsync(cancellationToken);

    public async Task<bool> DeleteAsync(Guid vehicleId, Guid recordId, CancellationToken cancellationToken = default)
    {
        var record = await db.MaintenanceRecords.FirstOrDefaultAsync(
            r => r.VehicleId == vehicleId && r.Id == recordId,
            cancellationToken);
        if (record is null)
            return false;

        db.MaintenanceRecords.Remove(record);
        return true;
    }
}
