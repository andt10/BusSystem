namespace VehicleService.Domain.Fleet;

public interface IMaintenanceRecordRepository
{
    Task AddAsync(MaintenanceRecord record, CancellationToken cancellationToken = default);
    Task<MaintenanceRecord?> GetByIdAsync(Guid vehicleId, Guid recordId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MaintenanceRecord>> ListByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid vehicleId, Guid recordId, CancellationToken cancellationToken = default);
}
