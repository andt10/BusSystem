using Microsoft.EntityFrameworkCore;
using NotificationService.Domain;

namespace NotificationService.Infrastructure.Persistence;

public sealed class NotificationLogRepository(NotificationDbContext db) : INotificationLogRepository
{
    public async Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default) =>
        await db.NotificationLogs.AddAsync(log, cancellationToken);

    public Task<NotificationLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.NotificationLogs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<NotificationLog>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.NotificationLogs.AsNoTracking().OrderByDescending(x => x.SentAt).ToListAsync(cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var log = await db.NotificationLogs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (log is null)
            return false;

        db.NotificationLogs.Remove(log);
        return true;
    }
}
