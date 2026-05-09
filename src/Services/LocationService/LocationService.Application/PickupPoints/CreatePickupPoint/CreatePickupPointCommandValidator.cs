using FluentValidation;

namespace LocationService.Application.PickupPoints.CreatePickupPoint;

public sealed class CreatePickupPointCommandValidator : AbstractValidator<CreatePickupPointCommand>
{
    public CreatePickupPointCommandValidator()
    {
        RuleFor(x => x.DistrictId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
