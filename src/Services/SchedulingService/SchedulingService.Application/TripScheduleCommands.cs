using MediatR;
using SchedulingService.Domain;

namespace SchedulingService.Application;

public sealed record TripScheduleDto(Guid Id, Guid RouteId, DateTimeOffset ScheduledAt, string? Notes, bool IsActive);

public sealed record ListTripSchedulesQuery : IRequest<IReadOnlyList<TripScheduleDto>>;
public sealed record GetTripScheduleQuery(Guid Id) : IRequest<TripScheduleDto?>;
public sealed record CreateTripScheduleCommand(Guid RouteId, DateTimeOffset ScheduledAt, string? Notes, bool IsActive) : IRequest<Guid>;
public sealed record UpdateTripScheduleCommand(Guid Id, Guid RouteId, DateTimeOffset ScheduledAt, string? Notes, bool IsActive) : IRequest<bool>;
public sealed record DeleteTripScheduleCommand(Guid Id) : IRequest<bool>;

public sealed class TripScheduleCommandHandlers(ITripScheduleRepository repo, IUnitOfWork uow)
    : IRequestHandler<ListTripSchedulesQuery, IReadOnlyList<TripScheduleDto>>,
        IRequestHandler<GetTripScheduleQuery, TripScheduleDto?>,
        IRequestHandler<CreateTripScheduleCommand, Guid>,
        IRequestHandler<UpdateTripScheduleCommand, bool>,
        IRequestHandler<DeleteTripScheduleCommand, bool>
{
    public async Task<IReadOnlyList<TripScheduleDto>> Handle(ListTripSchedulesQuery request, CancellationToken cancellationToken)
    {
        var items = await repo.ListAsync(cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<TripScheduleDto?> Handle(GetTripScheduleQuery request, CancellationToken cancellationToken)
    {
        var schedule = await repo.GetByIdAsync(request.Id, cancellationToken);
        return schedule is null ? null : ToDto(schedule);
    }

    public async Task<Guid> Handle(CreateTripScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = TripSchedule.Create(request.RouteId, request.ScheduledAt, request.Notes, request.IsActive);
        await repo.AddAsync(schedule, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return schedule.Id;
    }

    public async Task<bool> Handle(UpdateTripScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (schedule is null)
            return false;

        schedule.Update(request.RouteId, request.ScheduledAt, request.Notes, request.IsActive);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteTripScheduleCommand request, CancellationToken cancellationToken)
    {
        var deleted = await repo.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static TripScheduleDto ToDto(TripSchedule s) =>
        new(s.Id, s.RouteId, s.ScheduledAt, s.Notes, s.IsActive);
}
