using MediatR;

namespace BillingService.Application.Billing.CloseBillingPeriod;

public sealed record CloseBillingPeriodCommand(Guid PeriodId) : IRequest<bool>;
