namespace BookingService.Domain.VehicleRequests;

public interface IVehicleRequestRepository
{
    Task AddAsync(VehicleRequest request, CancellationToken cancellationToken = default);
    Task<VehicleRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<VehicleRequest> Items, int TotalCount)> ListAsync(
        Guid? requestedByUserId,
        VehicleRequestStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
