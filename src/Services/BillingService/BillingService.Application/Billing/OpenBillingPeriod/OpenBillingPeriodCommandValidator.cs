using FluentValidation;

namespace BillingService.Application.Billing.OpenBillingPeriod;

public sealed class OpenBillingPeriodCommandValidator : AbstractValidator<OpenBillingPeriodCommand>
{
    public OpenBillingPeriodCommandValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.Month).InclusiveBetween(1, 12);
        RuleFor(x => x.SupplierId).NotEmpty();
    }
}
