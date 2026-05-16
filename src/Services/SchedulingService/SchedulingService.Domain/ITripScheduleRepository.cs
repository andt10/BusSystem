namespace SchedulingService.Domain;

public interface ITripScheduleRepository
{
    Task AddAsync(TripSchedule schedule, CancellationToken cancellationToken = default);
    Task<TripSchedule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TripSchedule>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
