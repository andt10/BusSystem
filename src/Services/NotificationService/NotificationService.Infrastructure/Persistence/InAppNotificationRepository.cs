using Microsoft.EntityFrameworkCore;
using NotificationService.Domain;

namespace NotificationService.Infrastructure.Persistence;

public sealed class InAppNotificationRepository(NotificationDbContext db) : IInAppNotificationRepository
{
    public async Task AddAsync(InAppNotification notification, CancellationToken cancellationToken = default) =>
        await db.InAppNotifications.AddAsync(notification, cancellationToken);

    public Task<InAppNotification?> GetByIdForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken = default) =>
        db.InAppNotifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId, cancellationToken);

    public Task<bool> ExistsForUserAsync(Guid userId, string referenceKey, CancellationToken cancellationToken = default) =>
        db.InAppNotifications.AnyAsync(
            n => n.UserId == userId && n.ReferenceKey == referenceKey,
            cancellationToken);

    public async Task<(IReadOnlyList<InAppNotification> Items, int Total)> ListForUserAsync(
        Guid userId,
        bool? unreadOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = db.InAppNotifications.AsNoTracking().Where(n => n.UserId == userId);
        if (unreadOnly == true)
            query = query.Where(n => !n.IsRead);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public Task<int> CountUnreadAsync(Guid userId, CancellationToken cancellationToken = default) =>
        db.InAppNotifications.CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

    public async Task MarkAllReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await db.InAppNotifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), cancellationToken);
    }
}
