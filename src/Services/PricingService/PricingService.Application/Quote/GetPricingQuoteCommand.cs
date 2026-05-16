using Bus.BuildingBlocks.Contracts.Enums;
using FluentValidation;
using MediatR;
using PricingService.Application.FuelPrices;
using PricingService.Application.PricingRules;
using PricingService.Domain.FuelPrices;
using PricingService.Domain.Pricing;
using PricingService.Domain.PricingRules;

namespace PricingService.Application.Quote;

public sealed record GetPricingQuoteCommand(
    Guid? SupplierId,
    RouteType RouteType,
    VehicleType VehicleType,
    decimal DistanceKm,
    DateOnly AsOf) : IRequest<PricingQuoteDto>;

public sealed class GetPricingQuoteCommandValidator : AbstractValidator<GetPricingQuoteCommand>
{
    public GetPricingQuoteCommandValidator()
    {
        RuleFor(x => x.RouteType).IsInEnum();
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0);
    }
}

public sealed class GetPricingQuoteCommandHandler(
    IPricingRuleRepository rules,
    IFuelPriceRepository fuelPrices) : IRequestHandler<GetPricingQuoteCommand, PricingQuoteDto>
{
    public async Task<PricingQuoteDto> Handle(GetPricingQuoteCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.FindBestMatchAsync(
            request.SupplierId,
            (int)request.VehicleType,
            (int)request.RouteType,
            request.DistanceKm,
            request.AsOf,
            cancellationToken);

        if (rule is null)
            throw new InvalidOperationException("No matching pricing rule found.");

        var fuel = await fuelPrices.GetLatestOnOrBeforeAsync(request.AsOf, cancellationToken);
        var cost = PricingCalculator.CalculateEstimatedCostVnd(
            request.DistanceKm,
            rule.RatePerKmVnd,
            rule.FuelAdjustmentCoefficient);

        return new PricingQuoteDto(
            request.DistanceKm,
            rule.RatePerKmVnd,
            rule.FuelAdjustmentCoefficient,
            cost,
            fuel is null ? null : FuelPriceHandlers.Map(fuel),
            PricingRuleHandlers.Map(rule));
    }
}
