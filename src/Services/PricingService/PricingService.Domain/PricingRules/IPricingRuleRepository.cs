namespace PricingService.Domain.PricingRules;

public interface IPricingRuleRepository
{
    Task<PricingRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PricingRule>> ListAsync(CancellationToken cancellationToken = default);
    Task<PricingRule?> FindBestMatchAsync(
        Guid? supplierId,
        int vehicleType,
        int? routeType,
        decimal distanceKm,
        DateOnly asOf,
        CancellationToken cancellationToken = default);
    Task AddAsync(PricingRule entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(PricingRule entity, CancellationToken cancellationToken = default);
}
