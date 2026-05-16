namespace BillingService.Domain.Billing;

public interface IBillingPeriodRepository
{
    Task AddAsync(BillingPeriod period, CancellationToken cancellationToken = default);
    Task<BillingPeriod?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BillingPeriod>> ListAsync(int? year, int? month, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeleteLineAsync(Guid periodId, Guid lineId, CancellationToken cancellationToken = default);
}
