using FluentValidation;

namespace RouteService.Application.Routes.UpdateRoute;

public sealed class UpdateRouteCommandValidator : AbstractValidator<UpdateRouteCommand>
{
    public UpdateRouteCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0);
    }
}
