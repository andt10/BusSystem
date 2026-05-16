using MediatR;
using NotificationService.Domain;

namespace NotificationService.Application;

public sealed record NotificationLogDto(Guid Id, string Type, string Recipient, string Subject, string Status, DateTimeOffset SentAt);

public sealed record ListNotificationLogsQuery : IRequest<IReadOnlyList<NotificationLogDto>>;
public sealed record GetNotificationLogQuery(Guid Id) : IRequest<NotificationLogDto?>;
public sealed record CreateNotificationLogCommand(string Type, string Recipient, string Subject, string Status) : IRequest<Guid>;
public sealed record UpdateNotificationLogCommand(Guid Id, string Type, string Recipient, string Subject, string Status) : IRequest<bool>;
public sealed record DeleteNotificationLogCommand(Guid Id) : IRequest<bool>;

public sealed class NotificationLogCommandHandlers(INotificationLogRepository repo, IUnitOfWork uow)
    : IRequestHandler<ListNotificationLogsQuery, IReadOnlyList<NotificationLogDto>>,
        IRequestHandler<GetNotificationLogQuery, NotificationLogDto?>,
        IRequestHandler<CreateNotificationLogCommand, Guid>,
        IRequestHandler<UpdateNotificationLogCommand, bool>,
        IRequestHandler<DeleteNotificationLogCommand, bool>
{
    public async Task<IReadOnlyList<NotificationLogDto>> Handle(ListNotificationLogsQuery request, CancellationToken cancellationToken)
    {
        var items = await repo.ListAsync(cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<NotificationLogDto?> Handle(GetNotificationLogQuery request, CancellationToken cancellationToken)
    {
        var log = await repo.GetByIdAsync(request.Id, cancellationToken);
        return log is null ? null : ToDto(log);
    }

    public async Task<Guid> Handle(CreateNotificationLogCommand request, CancellationToken cancellationToken)
    {
        var log = NotificationLog.Create(request.Type, request.Recipient, request.Subject, request.Status);
        await repo.AddAsync(log, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return log.Id;
    }

    public async Task<bool> Handle(UpdateNotificationLogCommand request, CancellationToken cancellationToken)
    {
        var log = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (log is null)
            return false;

        log.Update(request.Type, request.Recipient, request.Subject, request.Status);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteNotificationLogCommand request, CancellationToken cancellationToken)
    {
        var deleted = await repo.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static NotificationLogDto ToDto(NotificationLog log) =>
        new(log.Id, log.Type, log.Recipient, log.Subject, log.Status, log.SentAt);
}
