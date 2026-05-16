namespace PricingService.Domain;

public interface IPricingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
