namespace VehicleService.Domain.Fleet;

public interface IVehicleRepository
{
    Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Vehicle?> GetByPlateAsync(string plateNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehicle>> ListAsync(
        Guid? categoryId,
        Guid? supplierId,
        VehicleStatus? status,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehicle>> ListAvailableAsync(DateOnly date, Guid? categoryId, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
