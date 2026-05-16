namespace VehicleService.Domain.Fleet;

public interface IVehicleImageStorage
{
    Task<string> SaveAsync(Guid vehicleId, Stream content, string fileName, CancellationToken cancellationToken = default);
    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}
