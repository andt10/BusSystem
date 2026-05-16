using Bus.BuildingBlocks.Contracts.Enums;

namespace PricingService.Application;

public sealed record FuelPriceDto(
    Guid Id,
    DateOnly Date,
    decimal PricePerLiter,
    string FuelType,
    string Source,
    DateTimeOffset CreatedAt);

public sealed record PricingRuleDto(
    Guid Id,
    string Name,
    Guid? SupplierId,
    RouteType? RouteType,
    VehicleType VehicleType,
    decimal? MinDistanceKm,
    decimal? MaxDistanceKm,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo);

public sealed record PricingQuoteDto(
    decimal DistanceKm,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    decimal EstimatedCostVnd,
    FuelPriceDto? FuelPrice,
    PricingRuleDto AppliedRule);
