using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;

namespace BookingService.Application.UsageHistory;

public sealed record GetUsageHistoryQuery(
    Guid UserId,
    int? Year,
    int? Month,
    BookingStatus? Status) : IRequest<IReadOnlyList<UsageHistoryItemDto>>;
