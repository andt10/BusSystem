using BillingService.Domain;
using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.CloseBillingPeriod;

public sealed class CloseBillingPeriodCommandHandler(
    IBillingPeriodRepository periods,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseBillingPeriodCommand, bool>
{
    public async Task<bool> Handle(CloseBillingPeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetAsync(request.PeriodId, cancellationToken);
        if (period is null)
            return false;

        try
        {
            period.Close();
        }
        catch (InvalidOperationException)
        {
            return false;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
