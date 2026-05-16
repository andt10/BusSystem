using MediatR;
using VehicleService.Domain.Fleet;

namespace VehicleService.Application.UsageLogs;

public sealed record VehicleUsageLogDto(
    Guid Id,
    Guid VehicleId,
    Guid BookingId,
    DateOnly UsageDate,
    decimal DistanceKm,
    Guid? DriverId,
    string? Notes,
    DateTimeOffset CreatedAt);

public sealed record ListVehicleUsageLogQuery(Guid VehicleId) : IRequest<IReadOnlyList<VehicleUsageLogDto>>;
public sealed record ListAllUsageLogsQuery(Guid? VehicleId, DateOnly? FromDate, DateOnly? ToDate) : IRequest<IReadOnlyList<VehicleUsageLogDto>>;
public sealed record GetUsageSummaryQuery : IRequest<IReadOnlyList<VehicleUsageSummary>>;

public sealed class UsageLogQueryHandlers(IVehicleUsageLogRepository logs, IVehicleRepository vehicles) :
    IRequestHandler<ListVehicleUsageLogQuery, IReadOnlyList<VehicleUsageLogDto>>,
    IRequestHandler<ListAllUsageLogsQuery, IReadOnlyList<VehicleUsageLogDto>>,
    IRequestHandler<GetUsageSummaryQuery, IReadOnlyList<VehicleUsageSummary>>
{
    public async Task<IReadOnlyList<VehicleUsageLogDto>> Handle(ListVehicleUsageLogQuery request, CancellationToken cancellationToken)
    {
        if (!await vehicles.ExistsAsync(request.VehicleId, cancellationToken))
            return [];

        var items = await logs.ListByVehicleAsync(request.VehicleId, cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<VehicleUsageLogDto>> Handle(ListAllUsageLogsQuery request, CancellationToken cancellationToken)
    {
        var items = await logs.ListAllAsync(request.VehicleId, request.FromDate, request.ToDate, cancellationToken);
        return items.Select(ToDto).ToList();
    }

    public Task<IReadOnlyList<VehicleUsageSummary>> Handle(GetUsageSummaryQuery request, CancellationToken cancellationToken) =>
        logs.GetSummaryAsync(cancellationToken);

    private static VehicleUsageLogDto ToDto(VehicleUsageLog l) =>
        new(l.Id, l.VehicleId, l.BookingId, l.UsageDate, l.DistanceKm, l.DriverId, l.Notes, l.CreatedAt);
}
