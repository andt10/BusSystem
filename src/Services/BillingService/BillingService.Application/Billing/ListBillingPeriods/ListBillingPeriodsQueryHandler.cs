using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.ListBillingPeriods;

public sealed class ListBillingPeriodsQueryHandler(IBillingPeriodRepository periods)
    : IRequestHandler<ListBillingPeriodsQuery, IReadOnlyList<BillingPeriodSummaryDto>>
{
    public async Task<IReadOnlyList<BillingPeriodSummaryDto>> Handle(
        ListBillingPeriodsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await periods.ListAsync(request.Year, request.Month, cancellationToken);
        return items.Select(p => new BillingPeriodSummaryDto(
            p.Id,
            p.Year,
            p.Month,
            p.Status.ToString(),
            p.TotalCostVnd,
            p.SupplierId)).ToList();
    }
}
