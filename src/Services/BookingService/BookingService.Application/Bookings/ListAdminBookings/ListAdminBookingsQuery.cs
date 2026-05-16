using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;

namespace BookingService.Application.Bookings.ListAdminBookings;

public sealed record ListAdminBookingsQuery(
    BookingStatus? Status,
    DateOnly? FromDate,
    DateOnly? ToDate) : IRequest<IReadOnlyList<BookingDto>>;
