namespace BillingService.Domain.Billing;

public interface IBillingPeriodRepository
{
    Task AddAsync(BillingPeriod period, CancellationToken cancellationToken = default);
    Task<BillingPeriod?> GetAsync(Guid id, CancellationToken cancellationToken = default);
}
