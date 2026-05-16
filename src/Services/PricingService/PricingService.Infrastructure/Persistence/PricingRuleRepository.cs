using Microsoft.EntityFrameworkCore;
using PricingService.Domain.PricingRules;

namespace PricingService.Infrastructure.Persistence;

public sealed class PricingRuleRepository(PricingDbContext db) : IPricingRuleRepository
{
    public Task<PricingRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.PricingRules.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PricingRule>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.PricingRules.AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

    public async Task<PricingRule?> FindBestMatchAsync(
        Guid? supplierId,
        int vehicleType,
        int? routeType,
        decimal distanceKm,
        DateOnly asOf,
        CancellationToken cancellationToken = default)
    {
        var query = db.PricingRules.AsNoTracking()
            .Where(r => r.VehicleType == vehicleType
                        && asOf >= r.EffectiveFrom
                        && (r.EffectiveTo == null || asOf <= r.EffectiveTo));

        if (supplierId.HasValue)
            query = query.Where(r => r.SupplierId == supplierId);
        else
            query = query.Where(r => r.SupplierId == null);

        if (routeType.HasValue)
            query = query.Where(r => r.RouteType == null || r.RouteType == routeType);

        var candidates = await query.ToListAsync(cancellationToken);

        return candidates
            .Where(r => r.MatchesDistance(distanceKm))
            .OrderByDescending(r => r.SupplierId.HasValue)
            .ThenByDescending(r => r.RouteType.HasValue)
            .ThenByDescending(r => r.EffectiveFrom)
            .FirstOrDefault();
    }

    public async Task AddAsync(PricingRule entity, CancellationToken cancellationToken = default) =>
        await db.PricingRules.AddAsync(entity, cancellationToken);

    public Task DeleteAsync(PricingRule entity, CancellationToken cancellationToken = default)
    {
        db.PricingRules.Remove(entity);
        return Task.CompletedTask;
    }
}
