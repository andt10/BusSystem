namespace NotificationService.Infrastructure.Alerts;

public interface IAdminUserResolver
{
    Task<IReadOnlyList<Guid>> GetAdminUserIdsAsync(CancellationToken cancellationToken = default);
}
