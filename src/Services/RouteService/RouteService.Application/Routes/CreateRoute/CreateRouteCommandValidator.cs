using FluentValidation;
using RouteDomain = RouteService.Domain.Routes;

namespace RouteService.Application.Routes.CreateRoute;

public sealed class CreateRouteCommandValidator : AbstractValidator<CreateRouteCommand>
{
    public CreateRouteCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.RouteType).IsInEnum();
        RuleFor(x => x.DistanceKm).GreaterThanOrEqualTo(0);
    }
}
