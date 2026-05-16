using MediatR;
using NotificationService.Domain;

namespace NotificationService.Application.InApp;

public sealed record GetMyNotificationsQuery(
    Guid UserId,
    bool? UnreadOnly,
    int Page,
    int PageSize) : IRequest<PagedInAppNotificationsDto>;

public sealed record GetMyUnreadCountQuery(Guid UserId) : IRequest<int>;

public sealed record MarkNotificationReadCommand(Guid UserId, Guid NotificationId) : IRequest<bool>;

public sealed class InAppNotificationHandlers(IInAppNotificationRepository repo, IUnitOfWork uow)
    : IRequestHandler<GetMyNotificationsQuery, PagedInAppNotificationsDto>,
        IRequestHandler<GetMyUnreadCountQuery, int>,
        IRequestHandler<MarkNotificationReadCommand, bool>
{
    public async Task<PagedInAppNotificationsDto> Handle(GetMyNotificationsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is < 1 or > 100 ? 20 : request.PageSize;
        var (items, total) = await repo.ListForUserAsync(
            request.UserId,
            request.UnreadOnly,
            page,
            pageSize,
            cancellationToken);
        var unread = await repo.CountUnreadAsync(request.UserId, cancellationToken);
        return new PagedInAppNotificationsDto(
            items.Select(ToDto).ToList(),
            total,
            page,
            pageSize,
            unread);
    }

    public Task<int> Handle(GetMyUnreadCountQuery request, CancellationToken cancellationToken) =>
        repo.CountUnreadAsync(request.UserId, cancellationToken);

    public async Task<bool> Handle(MarkNotificationReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await repo.GetByIdForUserAsync(request.NotificationId, request.UserId, cancellationToken);
        if (notification is null)
            return false;

        notification.MarkRead();
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static InAppNotificationDto ToDto(InAppNotification n) =>
        new(n.Id, n.Title, n.Body, n.Category, n.IsRead, n.CreatedAt);
}
