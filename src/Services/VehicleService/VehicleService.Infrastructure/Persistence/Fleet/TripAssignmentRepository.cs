using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence.Fleet;

public sealed class TripAssignmentRepository(VehicleDbContext db) : ITripAssignmentRepository
{
    public Task AddAsync(TripAssignment assignment, CancellationToken cancellationToken = default) =>
        db.TripAssignments.AddAsync(assignment, cancellationToken).AsTask();

    public Task<bool> IsDriverAssignedAsync(Guid driverId, DateOnly date, CancellationToken cancellationToken = default) =>
        db.TripAssignments.AnyAsync(x => x.DriverId == driverId && x.TravelDate == date, cancellationToken);

    public async Task<IReadOnlyList<TripAssignment>> ListByDateRangeAsync(
        DateOnly fromDate,
        DateOnly toDate,
        Guid? driverId,
        CancellationToken cancellationToken = default)
    {
        var q = db.TripAssignments.AsNoTracking()
            .Where(x => x.TravelDate >= fromDate && x.TravelDate <= toDate);
        if (driverId.HasValue)
            q = q.Where(x => x.DriverId == driverId.Value);
        return await q.OrderBy(x => x.TravelDate).ThenBy(x => x.ActualDepartureAt).ToListAsync(cancellationToken);
    }
}
