using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Internal;
using FluentValidation;
using MediatR;
using PricingService.Domain.PricingRules;

namespace PricingService.Application.Internal;

public sealed record GetSupplierPricingSnapshotQuery(Guid SupplierId, VehicleType VehicleType, DateOnly AsOf)
    : IRequest<SupplierPricingSnapshotDto?>;

public sealed class GetSupplierPricingSnapshotQueryValidator : AbstractValidator<GetSupplierPricingSnapshotQuery>
{
    public GetSupplierPricingSnapshotQueryValidator()
    {
        RuleFor(x => x.SupplierId).NotEmpty();
        RuleFor(x => x.VehicleType).IsInEnum();
    }
}

public sealed class GetSupplierPricingSnapshotQueryHandler(IPricingRuleRepository rules)
    : IRequestHandler<GetSupplierPricingSnapshotQuery, SupplierPricingSnapshotDto?>
{
    public async Task<SupplierPricingSnapshotDto?> Handle(
        GetSupplierPricingSnapshotQuery request,
        CancellationToken cancellationToken)
    {
        var rule = await rules.FindBestMatchAsync(
            request.SupplierId,
            (int)request.VehicleType,
            routeType: null,
            distanceKm: 0,
            request.AsOf,
            cancellationToken);

        if (rule is null)
            return null;

        return new SupplierPricingSnapshotDto(
            request.SupplierId,
            request.VehicleType,
            rule.RatePerKmVnd,
            rule.FuelAdjustmentCoefficient,
            DateTimeOffset.UtcNow);
    }
}
