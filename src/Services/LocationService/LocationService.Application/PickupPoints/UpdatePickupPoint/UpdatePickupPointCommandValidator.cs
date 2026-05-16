using FluentValidation;

namespace LocationService.Application.PickupPoints.UpdatePickupPoint;

public sealed class UpdatePickupPointCommandValidator : AbstractValidator<UpdatePickupPointCommand>
{
    public UpdatePickupPointCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DistrictId).NotEmpty();
    }
}
