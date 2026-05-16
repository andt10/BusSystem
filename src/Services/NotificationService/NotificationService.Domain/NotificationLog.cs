namespace NotificationService.Domain;

public sealed class NotificationLog
{
    private NotificationLog()
    {
    }

    public Guid Id { get; private set; }
    public string Type { get; private set; } = null!;
    public string Recipient { get; private set; } = null!;
    public string Subject { get; private set; } = null!;
    public string Status { get; private set; } = null!;
    public DateTimeOffset SentAt { get; private set; }

    public static NotificationLog Create(string type, string recipient, string subject, string status) =>
        new()
        {
            Id = Guid.NewGuid(),
            Type = type.Trim(),
            Recipient = recipient.Trim(),
            Subject = subject.Trim(),
            Status = status.Trim(),
            SentAt = DateTimeOffset.UtcNow
        };

    public void Update(string type, string recipient, string subject, string status)
    {
        Type = type.Trim();
        Recipient = recipient.Trim();
        Subject = subject.Trim();
        Status = status.Trim();
    }
}
