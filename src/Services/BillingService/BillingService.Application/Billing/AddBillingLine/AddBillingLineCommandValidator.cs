using FluentValidation;

namespace BillingService.Application.Billing.AddBillingLine;

public sealed class AddBillingLineCommandValidator : AbstractValidator<AddBillingLineCommand>
{
    public AddBillingLineCommandValidator()
    {
        RuleFor(x => x.BillingPeriodId).NotEmpty();
        RuleFor(x => x.RouteId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.RouteType).IsInEnum();
    }
}
