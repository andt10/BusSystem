using FluentValidation;

namespace BookingService.Application.Bookings.CreateBooking;

public sealed class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.RouteId).NotEmpty();
        RuleFor(x => x.PassengerCount).GreaterThan(0).LessThanOrEqualTo(60);
        RuleFor(x => x.TravelDate).GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(x => x.Passengers).NotEmpty();
        RuleForEach(x => x.Passengers).ChildRules(p =>
        {
            p.RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
            p.RuleFor(x => x.Phone).MaximumLength(30);
        });
    }
}
