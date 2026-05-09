using MediatR;

namespace BillingService.Application.Billing.OpenBillingPeriod;

public sealed record OpenBillingPeriodCommand(int Year, int Month, Guid SupplierId) : IRequest<Guid>;
