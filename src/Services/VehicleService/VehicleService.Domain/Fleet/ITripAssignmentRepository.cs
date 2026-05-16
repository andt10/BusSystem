namespace VehicleService.Domain.Fleet;

public interface ITripAssignmentRepository
{
    Task AddAsync(TripAssignment assignment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TripAssignment>> ListByDateRangeAsync(
        DateOnly fromDate,
        DateOnly toDate,
        Guid? driverId,
        CancellationToken cancellationToken = default);
    Task<bool> IsDriverAssignedAsync(Guid driverId, DateOnly date, CancellationToken cancellationToken = default);
}
