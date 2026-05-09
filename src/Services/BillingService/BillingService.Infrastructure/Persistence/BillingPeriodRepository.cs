using BillingService.Domain.Billing;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence;

public sealed class BillingPeriodRepository(BillingDbContext db) : IBillingPeriodRepository
{
    public async Task AddAsync(BillingPeriod period, CancellationToken cancellationToken = default)
    {
        await db.BillingPeriods.AddAsync(period, cancellationToken);
    }

    public Task<BillingPeriod?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.BillingPeriods.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
}
