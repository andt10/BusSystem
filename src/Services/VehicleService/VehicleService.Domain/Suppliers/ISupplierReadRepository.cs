namespace VehicleService.Domain.Suppliers;

public interface ISupplierReadRepository
{
    Task<Supplier?> GetWithTiersAsync(Guid supplierId, CancellationToken cancellationToken = default);
}
