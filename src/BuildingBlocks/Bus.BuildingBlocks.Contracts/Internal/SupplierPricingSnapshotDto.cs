using Bus.BuildingBlocks.Contracts.Enums;

namespace Bus.BuildingBlocks.Contracts.Internal;

/// <summary>
/// Snapshot returned by Vehicle internal API for Billing.
/// </summary>
public record SupplierPricingSnapshotDto(
    Guid SupplierId,
    VehicleType VehicleType,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    DateTimeOffset AsOf);
