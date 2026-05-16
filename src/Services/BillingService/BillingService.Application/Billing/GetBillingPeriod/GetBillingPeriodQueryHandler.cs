using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.GetBillingPeriod;

public sealed class GetBillingPeriodQueryHandler(IBillingPeriodRepository periods)
    : IRequestHandler<GetBillingPeriodQuery, BillingPeriodDetailDto?>
{
    public async Task<BillingPeriodDetailDto?> Handle(GetBillingPeriodQuery request, CancellationToken cancellationToken)
    {
        var period = await periods.GetAsync(request.Id, cancellationToken);
        if (period is null)
            return null;

        var lines = period.Lines.Select(l => new BillingLineDto(
            l.Id,
            l.RouteId,
            l.VehicleId,
            l.TripDate,
            l.RouteType.ToString(),
            l.DistanceKm,
            l.LineCostVnd)).ToList();

        return new BillingPeriodDetailDto(
            period.Id,
            period.Year,
            period.Month,
            period.Status.ToString(),
            period.TotalCostVnd,
            period.SupplierId,
            lines);
    }
}
