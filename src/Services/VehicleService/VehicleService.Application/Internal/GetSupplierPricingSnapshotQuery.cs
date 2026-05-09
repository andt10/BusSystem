using Bus.BuildingBlocks.Contracts.Internal;
using FluentValidation;
using MediatR;
using VehicleService.Domain.Suppliers;
using ContractVehicleType = Bus.BuildingBlocks.Contracts.Enums.VehicleType;
using DomainVehicleType = VehicleService.Domain.Suppliers.VehicleType;

namespace VehicleService.Application.Internal;

public sealed record GetSupplierPricingSnapshotQuery(Guid SupplierId, ContractVehicleType VehicleType, DateOnly AsOf)
    : IRequest<SupplierPricingSnapshotDto?>;

public sealed class GetSupplierPricingSnapshotQueryValidator : AbstractValidator<GetSupplierPricingSnapshotQuery>
{
    public GetSupplierPricingSnapshotQueryValidator()
    {
        RuleFor(x => x.SupplierId).NotEmpty();
        RuleFor(x => x.VehicleType).IsInEnum();
    }
}

public sealed class GetSupplierPricingSnapshotQueryHandler(ISupplierReadRepository suppliers)
    : IRequestHandler<GetSupplierPricingSnapshotQuery, SupplierPricingSnapshotDto?>
{
    public async Task<SupplierPricingSnapshotDto?> Handle(GetSupplierPricingSnapshotQuery request, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetWithTiersAsync(request.SupplierId, cancellationToken);
        if (supplier is null)
            return null;

        var tier = supplier.PricingTiers
            .Where(t => MapVehicleType(request.VehicleType) == t.VehicleType && t.IsEffectiveOn(request.AsOf))
            .OrderByDescending(t => t.EffectiveFrom)
            .FirstOrDefault();

        if (tier is null)
            return null;

        return new SupplierPricingSnapshotDto(
            supplier.Id,
            request.VehicleType,
            tier.RatePerKmVnd,
            supplier.FuelAdjustmentCoefficient,
            DateTimeOffset.UtcNow);
    }

    private static DomainVehicleType MapVehicleType(ContractVehicleType t) => t switch
    {
        ContractVehicleType.StandardBus => DomainVehicleType.StandardBus,
        ContractVehicleType.MiniBus => DomainVehicleType.MiniBus,
        ContractVehicleType.Van => DomainVehicleType.Van,
        _ => throw new ArgumentOutOfRangeException(nameof(t), t, null)
    };
}
