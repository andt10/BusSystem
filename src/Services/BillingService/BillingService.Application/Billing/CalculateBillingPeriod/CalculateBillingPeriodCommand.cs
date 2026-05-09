using MediatR;

namespace BillingService.Application.Billing.CalculateBillingPeriod;

public sealed record CalculateBillingPeriodCommand(Guid BillingPeriodId) : IRequest<decimal>;
