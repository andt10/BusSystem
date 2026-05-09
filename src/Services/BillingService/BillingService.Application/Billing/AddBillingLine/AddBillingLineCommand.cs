using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;

namespace BillingService.Application.Billing.AddBillingLine;

public sealed record AddBillingLineCommand(
    Guid BillingPeriodId,
    Guid RouteId,
    Guid VehicleId,
    DateOnly TripDate,
    BillingService.Domain.Billing.RouteType RouteType,
    decimal DistanceKm,
    VehicleType VehicleType) : IRequest<Guid>;
