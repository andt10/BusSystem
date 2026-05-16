namespace VehicleService.Domain.Fleet;

public interface IDriverRepository
{
    Task AddAsync(Driver driver, CancellationToken cancellationToken = default);
    Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Driver>> ListAsync(DriverStatus? status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Driver>> ListAvailableAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
