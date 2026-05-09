using BillingService.Application.Abstractions;
using BillingService.Domain;
using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.OpenBillingPeriod;

public sealed class OpenBillingPeriodCommandHandler(
    IBillingPeriodRepository periods,
    IFuelPriceProvider fuelPrices,
    IUnitOfWork unitOfWork) : IRequestHandler<OpenBillingPeriodCommand, Guid>
{
    public async Task<Guid> Handle(OpenBillingPeriodCommand request, CancellationToken cancellationToken)
    {
        var asOf = new DateOnly(request.Year, request.Month, 1);
        var fuel = await fuelPrices.GetLatestAsync(asOf, cancellationToken);
        var period = BillingPeriod.Open(request.Year, request.Month, request.SupplierId, fuel);
        await periods.AddAsync(period, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return period.Id;
    }
}
