namespace VehicleService.Domain.Fleet;

public interface IVehicleUsageLogRepository
{
    Task AddAsync(VehicleUsageLog log, CancellationToken cancellationToken = default);
    Task<bool> ExistsForBookingAsync(Guid bookingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VehicleUsageLog>> ListByVehicleAsync(Guid vehicleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VehicleUsageLog>> ListAllAsync(
        Guid? vehicleId,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VehicleUsageSummary>> GetSummaryAsync(CancellationToken cancellationToken = default);
}

public sealed record VehicleUsageSummary(
    Guid VehicleId,
    string PlateNumber,
    int TripCount,
    decimal TotalDistanceKm);
