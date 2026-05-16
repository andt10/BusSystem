namespace BookingService.Application.Abstractions;

public interface IAuditLogger
{
    Task LogAsync(string entityType, Guid entityId, string action, string? details = null, CancellationToken cancellationToken = default);
}
