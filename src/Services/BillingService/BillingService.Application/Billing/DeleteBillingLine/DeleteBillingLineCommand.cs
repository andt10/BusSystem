using MediatR;

namespace BillingService.Application.Billing.DeleteBillingLine;

public sealed record DeleteBillingLineCommand(Guid PeriodId, Guid LineId) : IRequest<bool>;
