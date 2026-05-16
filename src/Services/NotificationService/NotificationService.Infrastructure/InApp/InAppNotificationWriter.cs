using NotificationService.Application.Abstractions;
using NotificationService.Domain;

namespace NotificationService.Infrastructure.InApp;

public sealed class InAppNotificationWriter(
    IInAppNotificationRepository repo,
    IUnitOfWork uow) : IInAppNotificationWriter
{
    public async Task CreateForUsersAsync(
        IReadOnlyList<Guid> userIds,
        InAppAlertItem alert,
        CancellationToken cancellationToken = default)
    {
        if (userIds.Count == 0)
            return;

        var created = false;
        foreach (var userId in userIds.Distinct())
        {
            if (await repo.ExistsForUserAsync(userId, alert.ReferenceKey, cancellationToken))
                continue;

            await repo.AddAsync(
                InAppNotification.Create(userId, alert.Title, alert.Body, alert.Category, alert.ReferenceKey),
                cancellationToken);
            created = true;
        }

        if (created)
            await uow.SaveChangesAsync(cancellationToken);
    }
}
