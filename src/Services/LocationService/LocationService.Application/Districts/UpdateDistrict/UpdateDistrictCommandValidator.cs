using FluentValidation;

namespace LocationService.Application.Districts.UpdateDistrict;

public sealed class UpdateDistrictCommandValidator : AbstractValidator<UpdateDistrictCommand>
{
    public UpdateDistrictCommandValidator() =>
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
}
