namespace NotificationService.Application.InApp;

public sealed record InAppNotificationDto(
    Guid Id,
    string Title,
    string Body,
    string Category,
    bool IsRead,
    DateTimeOffset CreatedAt);

public sealed record PagedInAppNotificationsDto(
    IReadOnlyList<InAppNotificationDto> Items,
    int Total,
    int Page,
    int PageSize,
    int UnreadCount);
