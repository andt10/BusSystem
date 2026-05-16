using MediatR;

namespace BillingService.Application.Billing.GetBillingPeriod;

public sealed record GetBillingPeriodQuery(Guid Id) : IRequest<BillingPeriodDetailDto?>;

public sealed record BillingPeriodDetailDto(
    Guid Id,
    int Year,
    int Month,
    string Status,
    decimal TotalCostVnd,
    Guid SupplierId,
    IReadOnlyList<BillingLineDto> Lines);

public sealed record BillingLineDto(
    Guid Id,
    Guid RouteId,
    Guid VehicleId,
    DateOnly TripDate,
    string RouteType,
    decimal DistanceKm,
    decimal LineCostVnd);
