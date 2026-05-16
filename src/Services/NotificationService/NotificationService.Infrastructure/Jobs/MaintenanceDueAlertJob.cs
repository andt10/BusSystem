using NotificationService.Application.Abstractions;
using NotificationService.Infrastructure.Alerts;

namespace NotificationService.Infrastructure.Jobs;

public interface IMaintenanceDueAlertJob
{
    Task RunAsync(CancellationToken cancellationToken = default);
}

public sealed class MaintenanceDueAlertJob(
    IMaintenanceAlertSource alertSource,
    IAdminUserResolver adminUsers,
    IInAppNotificationWriter writer) : IMaintenanceDueAlertJob
{
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        var adminIds = await adminUsers.GetAdminUserIdsAsync(cancellationToken);
        var alerts = await alertSource.GetAlertsAsync(cancellationToken);
        foreach (var alert in alerts)
        {
            var recipients = alert.TargetUserId is Guid target
                ? (IReadOnlyList<Guid>)[target]
                : adminIds;
            if (recipients.Count == 0)
                continue;

            await writer.CreateForUsersAsync(recipients, alert, cancellationToken);
        }
    }
}
