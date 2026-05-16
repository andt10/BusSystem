using VehicleService.Domain.Suppliers;

namespace VehicleService.Application.Suppliers;

public sealed record SupplierDto(Guid Id, string Name, string ContractNo, decimal FuelAdjustmentCoefficient, IReadOnlyList<PricingTierDto> Tiers);

public sealed record PricingTierDto(
    Guid Id,
    Guid SupplierId,
    VehicleType VehicleType,
    decimal RatePerKmVnd,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo);

public static class SupplierMapping
{
    public static SupplierDto ToDto(Supplier s) =>
        new(s.Id, s.Name, s.ContractNo, s.FuelAdjustmentCoefficient,
            s.PricingTiers.Select(t => new PricingTierDto(t.Id, t.SupplierId, t.VehicleType, t.RatePerKmVnd, t.EffectiveFrom, t.EffectiveTo)).ToList());
}
