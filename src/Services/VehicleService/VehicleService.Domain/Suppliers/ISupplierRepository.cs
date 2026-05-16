namespace VehicleService.Domain.Suppliers;

public interface ISupplierRepository : ISupplierReadRepository
{
    Task AddAsync(Supplier supplier, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PricingTier?> GetTierByIdAsync(Guid tierId, CancellationToken cancellationToken = default);
    Task<bool> DeleteTierAsync(Guid tierId, CancellationToken cancellationToken = default);
}
