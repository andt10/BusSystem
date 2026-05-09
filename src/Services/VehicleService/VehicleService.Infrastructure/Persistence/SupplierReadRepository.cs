using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Infrastructure.Persistence;

public sealed class SupplierReadRepository(VehicleDbContext db) : ISupplierReadRepository
{
    public Task<Supplier?> GetWithTiersAsync(Guid supplierId, CancellationToken cancellationToken = default) =>
        db.Suppliers.AsNoTracking().Include(s => s.PricingTiers).FirstOrDefaultAsync(s => s.Id == supplierId, cancellationToken);
}
