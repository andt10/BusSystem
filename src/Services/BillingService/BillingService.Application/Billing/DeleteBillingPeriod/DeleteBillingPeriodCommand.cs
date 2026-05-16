using MediatR;

namespace BillingService.Application.Billing.DeleteBillingPeriod;

public sealed record DeleteBillingPeriodCommand(Guid PeriodId) : IRequest<bool>;
