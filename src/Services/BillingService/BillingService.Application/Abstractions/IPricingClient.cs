using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Internal;

namespace BillingService.Application.Abstractions;

public interface IPricingClient
{
    Task<SupplierPricingSnapshotDto?> GetSupplierPricingSnapshotAsync(
        Guid supplierId,
        VehicleType vehicleType,
        DateOnly asOf,
        CancellationToken cancellationToken = default);
}
