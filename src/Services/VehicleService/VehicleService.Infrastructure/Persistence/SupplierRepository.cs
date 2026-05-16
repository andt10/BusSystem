using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Infrastructure.Persistence;

public sealed class SupplierRepository(VehicleDbContext db) : ISupplierRepository
{
    public async Task AddAsync(Supplier supplier, CancellationToken cancellationToken = default) =>
        await db.Suppliers.AddAsync(supplier, cancellationToken);

    public Task<Supplier?> GetWithTiersAsync(Guid supplierId, CancellationToken cancellationToken = default) =>
        db.Suppliers.Include(s => s.PricingTiers).FirstOrDefaultAsync(s => s.Id == supplierId, cancellationToken);

    public async Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.Suppliers.AsNoTracking().Include(s => s.PricingTiers).OrderBy(s => s.Name).ToListAsync(cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (supplier is null)
            return false;

        db.Suppliers.Remove(supplier);
        return true;
    }

    public Task<PricingTier?> GetTierByIdAsync(Guid tierId, CancellationToken cancellationToken = default) =>
        db.PricingTiers.FirstOrDefaultAsync(t => t.Id == tierId, cancellationToken);

    public async Task<bool> DeleteTierAsync(Guid tierId, CancellationToken cancellationToken = default)
    {
        var tier = await db.PricingTiers.FirstOrDefaultAsync(t => t.Id == tierId, cancellationToken);
        if (tier is null)
            return false;

        db.PricingTiers.Remove(tier);
        return true;
    }
}
