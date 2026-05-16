using BookingService.Application.Abstractions;
using BookingService.Domain.Audit;
using BookingService.Infrastructure.Persistence;

namespace BookingService.Infrastructure.Audit;

public sealed class EfAuditLogger(BookingDbContext db, ICurrentUserContext currentUser) : IAuditLogger
{
    public Task LogAsync(string entityType, Guid entityId, string action, string? details = null, CancellationToken cancellationToken = default)
    {
        db.AuditLogs.Add(AuditLogEntry.Create(entityType, entityId, action, currentUser.UserId, details));
        return Task.CompletedTask;
    }
}
