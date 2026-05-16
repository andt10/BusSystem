namespace VehicleService.Domain.Fleet;

public interface IVehicleFeatureRepository
{
    Task<IReadOnlyList<VehicleFeature>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> AllExistAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
}
