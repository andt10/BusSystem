using BillingService.Domain;
using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.DeleteBillingPeriod;

public sealed class DeleteBillingPeriodCommandHandler(
    IBillingPeriodRepository periods,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteBillingPeriodCommand, bool>
{
    public async Task<bool> Handle(DeleteBillingPeriodCommand request, CancellationToken cancellationToken)
    {
        var deleted = await periods.DeleteAsync(request.PeriodId, cancellationToken);
        if (!deleted)
            return false;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
