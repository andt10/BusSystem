using FluentValidation;

namespace LocationService.Application.Waypoints.UpdateWaypoint;

public sealed class UpdateWaypointCommandValidator : AbstractValidator<UpdateWaypointCommand>
{
    public UpdateWaypointCommandValidator()
    {
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.Sequence).GreaterThanOrEqualTo(0);
    }
}
