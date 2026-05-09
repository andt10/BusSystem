using BillingService.Application.Abstractions;
using BillingService.Domain;
using BillingService.Domain.Billing;
using MediatR;

namespace BillingService.Application.Billing.AddBillingLine;

public sealed class AddBillingLineCommandHandler(
    IBillingPeriodRepository periods,
    IVehiclePricingClient vehiclePricing,
    IUnitOfWork unitOfWork) : IRequestHandler<AddBillingLineCommand, Guid>
{
    public async Task<Guid> Handle(AddBillingLineCommand request, CancellationToken cancellationToken)
    {
        var period = await periods.GetAsync(request.BillingPeriodId, cancellationToken)
                     ?? throw new KeyNotFoundException("Billing period not found.");

        if (period.Status != BillingPeriodStatus.Draft)
            throw new InvalidOperationException("Period is not draft.");

        var snapshot = await vehiclePricing.GetSupplierPricingSnapshotAsync(
            period.SupplierId,
            request.VehicleType,
            request.TripDate,
            cancellationToken);

        if (snapshot is null)
            throw new InvalidOperationException("Supplier pricing snapshot unavailable.");

        var line = BillingLine.Create(
            period.Id,
            request.RouteId,
            request.VehicleId,
            request.TripDate,
            request.RouteType,
            request.DistanceKm,
            snapshot.RatePerKmVnd,
            snapshot.FuelAdjustmentCoefficient);

        period.AddLine(line);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return line.Id;
    }
}
