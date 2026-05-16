using BookingService.Domain;
using MediatR;

namespace BookingService.Application.UsageHistory;

public sealed class GetUsageHistoryQueryHandler(IBookingRepository bookings)
    : IRequestHandler<GetUsageHistoryQuery, IReadOnlyList<UsageHistoryItemDto>>
{
    public async Task<IReadOnlyList<UsageHistoryItemDto>> Handle(GetUsageHistoryQuery request, CancellationToken cancellationToken)
    {
        var items = await bookings.ListUsageHistoryAsync(
            request.UserId,
            request.Year,
            request.Month,
            request.Status,
            cancellationToken);

        return items
            .Select(b => new UsageHistoryItemDto(
                b.Id,
                b.TravelDate,
                string.IsNullOrWhiteSpace(b.RouteName) ? $"Tuyến {b.RouteId:N}" : b.RouteName,
                string.IsNullOrWhiteSpace(b.RouteType) ? "Daily" : b.RouteType,
                b.Status,
                b.RequestedVehicleType,
                b.AssignedVehiclePlate,
                b.DriverName,
                b.PassengerCount,
                b.PriceVnd,
                b.CreatedAt,
                b.CompletedAt))
            .ToList();
    }
}
