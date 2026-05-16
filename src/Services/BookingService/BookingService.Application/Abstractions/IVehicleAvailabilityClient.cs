using Bus.BuildingBlocks.Contracts.Internal;

namespace BookingService.Application.Abstractions;

public interface IVehicleAvailabilityClient
{
    Task<VehicleAvailabilityDto?> CheckAvailabilityAsync(
        Guid vehicleId,
        DateOnly date,
        CancellationToken cancellationToken = default);
}
