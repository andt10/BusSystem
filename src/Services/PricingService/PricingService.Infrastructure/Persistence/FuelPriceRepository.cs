using Microsoft.EntityFrameworkCore;
using PricingService.Domain.FuelPrices;

namespace PricingService.Infrastructure.Persistence;

public sealed class FuelPriceRepository(PricingDbContext db) : IFuelPriceRepository
{
    public Task<FuelPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.FuelPrices.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<FuelPrice?> GetLatestOnOrBeforeAsync(DateOnly asOf, CancellationToken cancellationToken = default) =>
        db.FuelPrices.AsNoTracking()
            .Where(x => x.Date <= asOf)
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<FuelPrice>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.FuelPrices.AsNoTracking()
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(FuelPrice entity, CancellationToken cancellationToken = default) =>
        await db.FuelPrices.AddAsync(entity, cancellationToken);

    public Task DeleteAsync(FuelPrice entity, CancellationToken cancellationToken = default)
    {
        db.FuelPrices.Remove(entity);
        return Task.CompletedTask;
    }
}
