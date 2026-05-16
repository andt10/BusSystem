using MediatR;

namespace BillingService.Application.Billing.ListBillingPeriods;

public sealed record ListBillingPeriodsQuery(int? Year, int? Month) : IRequest<IReadOnlyList<BillingPeriodSummaryDto>>;

public sealed record BillingPeriodSummaryDto(
    Guid Id,
    int Year,
    int Month,
    string Status,
    decimal TotalCostVnd,
    Guid SupplierId);
