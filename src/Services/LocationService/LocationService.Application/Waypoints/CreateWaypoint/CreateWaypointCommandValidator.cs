using FluentValidation;

namespace LocationService.Application.Waypoints.CreateWaypoint;

public sealed class CreateWaypointCommandValidator : AbstractValidator<CreateWaypointCommand>
{
    public CreateWaypointCommandValidator()
    {
        RuleFor(x => x.PickupPointId).NotEmpty();
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
    }
}
