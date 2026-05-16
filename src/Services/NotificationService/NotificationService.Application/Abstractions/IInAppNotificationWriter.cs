namespace NotificationService.Application.Abstractions;

public sealed record InAppAlertItem(
    string ReferenceKey,
    string Title,
    string Body,
    string Category,
    Guid? TargetUserId = null);

public interface IInAppNotificationWriter
{
    Task CreateForUsersAsync(
        IReadOnlyList<Guid> userIds,
        InAppAlertItem alert,
        CancellationToken cancellationToken = default);
}
