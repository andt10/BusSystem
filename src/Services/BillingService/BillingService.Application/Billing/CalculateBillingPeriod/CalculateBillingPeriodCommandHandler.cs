using BillingService.Domain;
using BillingService.Domain.Billing;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using MediatR;

namespace BillingService.Application.Billing.CalculateBillingPeriod;

public sealed class CalculateBillingPeriodCommandHandler(
    IBillingPeriodRepository periods,
    IUnitOfWork unitOfWork,
    IPublishEndpoint publishEndpoint) : IRequestHandler<CalculateBillingPeriodCommand, decimal>
{
    public async Task<decimal> Handle(CalculateBillingPeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetAsync(request.BillingPeriodId, cancellationToken)
                     ?? throw new KeyNotFoundException("Billing period not found.");

        period.Calculate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publishEndpoint.Publish(
            new CostCalculatedIntegrationEvent(period.Id, period.Year, period.Month, period.TotalCostVnd, DateTimeOffset.UtcNow),
            cancellationToken);
        await publishEndpoint.Publish(
            new BillingGeneratedIntegrationEvent(period.Id, period.Year, period.Month, period.TotalCostVnd, DateTimeOffset.UtcNow),
            cancellationToken);

        return period.TotalCostVnd;
    }
}
