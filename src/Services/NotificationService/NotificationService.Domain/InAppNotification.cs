namespace NotificationService.Domain;

public sealed class InAppNotification
{
    private InAppNotification()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public string Category { get; private set; } = null!;
    public string ReferenceKey { get; private set; } = null!;
    public bool IsRead { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static InAppNotification Create(
        Guid userId,
        string title,
        string body,
        string category,
        string referenceKey) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title.Trim(),
            Body = body.Trim(),
            Category = category.Trim(),
            ReferenceKey = referenceKey.Trim(),
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

    public void MarkRead() => IsRead = true;
}
