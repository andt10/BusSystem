using BillingService.Domain;
using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.ApproveBillingPeriod;

public sealed class ApproveBillingPeriodCommandHandler(
    IBillingPeriodRepository periods,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveBillingPeriodCommand, bool>
{
    public async Task<bool> Handle(ApproveBillingPeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetAsync(request.PeriodId, cancellationToken);
        if (period is null)
            return false;

        try
        {
            period.Approve();
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
