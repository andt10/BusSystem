namespace BookingService.Domain.Audit;

public sealed class AuditLogEntry
{
    private AuditLogEntry()
    {
    }

    public Guid Id { get; private set; }
    public string EntityType { get; private set; } = null!;
    public Guid EntityId { get; private set; }
    public string Action { get; private set; } = null!;
    public Guid? ActorUserId { get; private set; }
    public string? Details { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    public static AuditLogEntry Create(string entityType, Guid entityId, string action, Guid? actorUserId, string? details)
    {
        return new AuditLogEntry
        {
            Id = Guid.NewGuid(),
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            ActorUserId = actorUserId,
            Details = details,
            OccurredAt = DateTimeOffset.UtcNow
        };
    }
}
