namespace VehicleService.Domain.Fleet;

public interface IVehicleCategoryRepository
{
    Task AddAsync(VehicleCategory category, CancellationToken cancellationToken = default);
    Task<VehicleCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<VehicleCategory?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VehicleCategory>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasVehiclesAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
