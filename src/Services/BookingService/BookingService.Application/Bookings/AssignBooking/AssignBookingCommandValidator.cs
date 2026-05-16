using FluentValidation;

namespace BookingService.Application.Bookings.AssignBooking;

public sealed class AssignBookingCommandValidator : AbstractValidator<AssignBookingCommand>
{
    public AssignBookingCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.DriverId).NotEmpty();
        RuleFor(x => x.PriceVnd).GreaterThanOrEqualTo(0);
    }
}
