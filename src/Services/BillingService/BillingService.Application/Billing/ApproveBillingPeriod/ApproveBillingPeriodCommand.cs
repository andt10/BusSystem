using MediatR;

namespace BillingService.Application.Billing.ApproveBillingPeriod;

public sealed record ApproveBillingPeriodCommand(Guid PeriodId) : IRequest<bool>;
