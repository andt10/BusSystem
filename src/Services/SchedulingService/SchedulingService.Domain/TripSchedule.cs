namespace SchedulingService.Domain;

public sealed class TripSchedule
{
    private TripSchedule()
    {
    }

    public Guid Id { get; private set; }
    public Guid RouteId { get; private set; }
    public DateTimeOffset ScheduledAt { get; private set; }
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; }

    public static TripSchedule Create(Guid routeId, DateTimeOffset scheduledAt, string? notes, bool isActive = true) =>
        new()
        {
            Id = Guid.NewGuid(),
            RouteId = routeId,
            ScheduledAt = scheduledAt,
            Notes = notes?.Trim(),
            IsActive = isActive
        };

    public void Update(Guid routeId, DateTimeOffset scheduledAt, string? notes, bool isActive)
    {
        RouteId = routeId;
        ScheduledAt = scheduledAt;
        Notes = notes?.Trim();
        IsActive = isActive;
    }
}
