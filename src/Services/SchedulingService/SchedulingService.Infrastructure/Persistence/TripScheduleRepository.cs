using Microsoft.EntityFrameworkCore;
using SchedulingService.Domain;

namespace SchedulingService.Infrastructure.Persistence;

public sealed class TripScheduleRepository(SchedulingDbContext db) : ITripScheduleRepository
{
    public async Task AddAsync(TripSchedule schedule, CancellationToken cancellationToken = default) =>
        await db.TripSchedules.AddAsync(schedule, cancellationToken);

    public Task<TripSchedule?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.TripSchedules.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<TripSchedule>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.TripSchedules.AsNoTracking().OrderBy(x => x.ScheduledAt).ToListAsync(cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var schedule = await db.TripSchedules.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (schedule is null)
            return false;

        db.TripSchedules.Remove(schedule);
        return true;
    }
}
