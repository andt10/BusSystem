using FluentValidation;
using MediatR;

namespace BookingService.Application.Bookings.RateBooking;

public sealed record RateBookingCommand(Guid UserId, Guid BookingId, int Stars, string? Comment) : IRequest<bool>;

public sealed class RateBookingCommandValidator : AbstractValidator<RateBookingCommand>
{
    public RateBookingCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Stars).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(1000);
    }
}
