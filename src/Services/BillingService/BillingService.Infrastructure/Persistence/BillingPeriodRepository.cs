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

    public async Task<IReadOnlyList<BillingPeriod>> ListAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var q = db.BillingPeriods.AsNoTracking().AsQueryable();
        if (year is not null)
            q = q.Where(p => p.Year == year);
        if (month is not null)
            q = q.Where(p => p.Month == month);
        return await q.OrderByDescending(p => p.Year).ThenByDescending(p => p.Month).ToListAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var period = await db.BillingPeriods.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (period is null)
            return false;

        if (period.Status != BillingPeriodStatus.Draft)
            return false;

        db.BillingLines.RemoveRange(period.Lines);
        db.BillingPeriods.Remove(period);
        return true;
    }

    public async Task<bool> DeleteLineAsync(Guid periodId, Guid lineId, CancellationToken cancellationToken = default)
    {
        var period = await db.BillingPeriods.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == periodId, cancellationToken);
        if (period is null || period.Status != BillingPeriodStatus.Draft)
            return false;

        var line = period.Lines.FirstOrDefault(l => l.Id == lineId);
        if (line is null)
            return false;

        period.RemoveLine(lineId);
        db.BillingLines.Remove(line);
        return true;
    }
}
