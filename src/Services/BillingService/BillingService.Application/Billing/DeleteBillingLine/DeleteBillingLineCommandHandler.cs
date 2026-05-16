using BillingService.Domain;
using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.DeleteBillingLine;

public sealed class DeleteBillingLineCommandHandler(
    IBillingPeriodRepository periods,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteBillingLineCommand, bool>
{
    public async Task<bool> Handle(DeleteBillingLineCommand request, CancellationToken cancellationToken)
    {
        var deleted = await periods.DeleteLineAsync(request.PeriodId, request.LineId, cancellationToken);
        if (!deleted)
            return false;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
