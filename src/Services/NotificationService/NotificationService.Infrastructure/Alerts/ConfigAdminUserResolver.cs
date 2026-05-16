using Microsoft.Extensions.Options;
using NotificationService.Infrastructure.Options;

namespace NotificationService.Infrastructure.Alerts;

public sealed class ConfigAdminUserResolver(IOptions<AlertOptions> options) : IAdminUserResolver
{
    public Task<IReadOnlyList<Guid>> GetAdminUserIdsAsync(CancellationToken cancellationToken = default)
    {
        var ids = options.Value.AdminUserIds
            .Select(s => Guid.TryParse(s, out var id) ? id : Guid.Empty)
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        return Task.FromResult<IReadOnlyList<Guid>>(ids);
    }
}
