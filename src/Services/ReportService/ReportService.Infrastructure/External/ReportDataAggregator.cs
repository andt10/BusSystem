using System.Net.Http.Json;
using System.Text.Json;
using ReportService.Application.Abstractions;
using ReportService.Domain.Models;

namespace ReportService.Infrastructure.External;

public sealed class ReportDataAggregator(IHttpClientFactory httpClientFactory)
    : IReportDataProvider
{
    private const string DemandNote =
        "Grouped by route type from billing lines until BookingService and VehicleCategory are available.";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private HttpClient BillingClient => httpClientFactory.CreateClient("ReportBilling");
    private HttpClient SchedulingClient => httpClientFactory.CreateClient("ReportScheduling");
    private HttpClient RouteClient => httpClientFactory.CreateClient("ReportRoute");
    private HttpClient VehicleClient => httpClientFactory.CreateClient("ReportVehicle");

    public async Task<VehicleUsageReport> GetVehicleUsageAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var lines = await FetchAllBillingLinesAsync(null, null, cancellationToken);
        var items = lines
            .Where(l => l.TripDate >= from && l.TripDate <= to)
            .GroupBy(l => l.VehicleId)
            .Select(g => new VehicleUsageRow(
                g.Key,
                g.Count(),
                g.Sum(x => x.DistanceKm),
                g.Sum(x => x.LineCostVnd)))
            .OrderByDescending(r => r.TripCount)
            .ToList();

        return new VehicleUsageReport(from, to, items);
    }

    public async Task<BookingSummaryReport> GetBookingSummaryAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var lines = await FetchAllBillingLinesAsync(year, month, cancellationToken);
        var trips = await SchedulingClient.GetFromJsonAsync<List<TripScheduleJson>>(
            "/api/scheduling/trips",
            JsonOptions,
            cancellationToken) ?? [];

        var scheduledCount = trips.Count(t =>
            (!year.HasValue || t.ScheduledAt.Year == year.Value) &&
            (!month.HasValue || t.ScheduledAt.Month == month.Value));

        var byType = lines
            .GroupBy(l => l.RouteType)
            .Select(g => new BookingSummaryByRouteTypeRow(g.Key, g.Count(), g.Sum(x => x.LineCostVnd)))
            .OrderByDescending(x => x.TripCount)
            .ToList();

        return new BookingSummaryReport(
            year,
            month,
            lines.Count,
            lines.Sum(l => l.LineCostVnd),
            byType,
            scheduledCount);
    }

    public async Task<CostBySupplierReport> GetCostBySupplierAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var periods = await FetchBillingPeriodsAsync(year, month, cancellationToken);
        var supplierNames = await FetchSupplierNamesAsync(cancellationToken);

        var items = periods
            .GroupBy(p => p.SupplierId)
            .Select(g => new CostBySupplierItemRow(
                g.Key,
                supplierNames.GetValueOrDefault(g.Key, g.Key.ToString()),
                g.Sum(p => p.TotalCostVnd),
                g.Count()))
            .OrderByDescending(x => x.TotalCostVnd)
            .ToList();

        return new CostBySupplierReport(year, month, items);
    }

    public async Task<CostByRouteReport> GetCostByRouteAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var lines = await FetchAllBillingLinesAsync(year, month, cancellationToken);
        var routes = await FetchRoutesAsync(cancellationToken);

        var items = lines
            .GroupBy(l => l.RouteId)
            .Select(g =>
            {
                routes.TryGetValue(g.Key, out var route);
                return new CostByRouteItemRow(
                    g.Key,
                    route?.Name ?? g.Key.ToString(),
                    route?.RouteType ?? "Unknown",
                    g.Count(),
                    g.Sum(x => x.LineCostVnd));
            })
            .OrderByDescending(x => x.TotalCostVnd)
            .ToList();

        return new CostByRouteReport(year, month, items);
    }

    public async Task<VehicleTypeDemandReport> GetVehicleTypeDemandAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken = default)
    {
        var lines = await FetchAllBillingLinesAsync(year, month, cancellationToken);
        var items = lines
            .GroupBy(l => l.RouteType)
            .Select(g => new VehicleTypeDemandItemRow(g.Key, g.Count(), g.Sum(x => x.LineCostVnd)))
            .OrderByDescending(x => x.TripCount)
            .ToList();

        return new VehicleTypeDemandReport(year, month, items, DemandNote);
    }

    public async Task<TopRoutesReport> GetTopRoutesAsync(
        int? year,
        int? month,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var cappedLimit = limit is < 1 or > 50 ? 10 : limit;
        var lines = await FetchAllBillingLinesAsync(year, month, cancellationToken);
        var routes = await FetchRoutesAsync(cancellationToken);

        var items = lines
            .GroupBy(l => l.RouteId)
            .Select(g =>
            {
                routes.TryGetValue(g.Key, out var route);
                return new TopRouteItemRow(
                    g.Key,
                    route?.Name ?? g.Key.ToString(),
                    route?.RouteType ?? "Unknown",
                    g.Count(),
                    g.Sum(x => x.LineCostVnd));
            })
            .OrderByDescending(x => x.TripCount)
            .ThenByDescending(x => x.TotalCostVnd)
            .Take(cappedLimit)
            .ToList();

        return new TopRoutesReport(year, month, cappedLimit, items);
    }

    public async Task<MonthlySummaryReport> GetMonthlySummaryAsync(int year, CancellationToken cancellationToken = default)
    {
        var periods = await FetchBillingPeriodsAsync(year, null, cancellationToken);
        var lines = await FetchAllBillingLinesAsync(year, null, cancellationToken);

        var months = Enumerable.Range(1, 12)
            .Select(month =>
            {
                var monthPeriods = periods.Where(p => p.Month == month).ToList();
                var monthLines = lines.Where(l => l.TripDate.Month == month).ToList();
                return new MonthlySummaryItemRow(
                    month,
                    monthLines.Count,
                    monthLines.Sum(l => l.LineCostVnd),
                    monthPeriods.Count);
            })
            .ToList();

        return new MonthlySummaryReport(year, months);
    }

    public async Task<AnnualSummaryReport> GetAnnualSummaryAsync(int? year, CancellationToken cancellationToken = default)
    {
        var currentYear = year ?? DateTime.UtcNow.Year;
        var previousYear = currentYear - 1;

        var current = await BuildYearRowAsync(currentYear, cancellationToken);
        var previous = await BuildYearRowAsync(previousYear, cancellationToken);

        return new AnnualSummaryReport(
            currentYear,
            previousYear,
            current,
            previous,
            new AnnualSummaryComparisonRow(
                current.TripCount - previous.TripCount,
                PercentChange(previous.TripCount, current.TripCount),
                current.TotalCostVnd - previous.TotalCostVnd,
                PercentChange(previous.TotalCostVnd, current.TotalCostVnd)));
    }

    private async Task<AnnualSummaryYearRow> BuildYearRowAsync(int year, CancellationToken cancellationToken)
    {
        var periods = await FetchBillingPeriodsAsync(year, null, cancellationToken);
        var lines = await FetchAllBillingLinesAsync(year, null, cancellationToken);
        return new AnnualSummaryYearRow(year, lines.Count, lines.Sum(l => l.LineCostVnd), periods.Count);
    }

    private async Task<List<BillingLineJson>> FetchAllBillingLinesAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken)
    {
        var periods = await FetchBillingPeriodsAsync(year, month, cancellationToken);
        var allLines = new List<BillingLineJson>();

        foreach (var period in periods)
        {
            var detail = await BillingClient.GetFromJsonAsync<BillingPeriodDetailJson>(
                $"/api/billing/periods/{period.Id}",
                JsonOptions,
                cancellationToken);
            if (detail?.Lines is { Count: > 0 })
                allLines.AddRange(detail.Lines);
        }

        return allLines;
    }

    private async Task<List<BillingPeriodJson>> FetchBillingPeriodsAsync(
        int? year,
        int? month,
        CancellationToken cancellationToken)
    {
        var query = new List<string>();
        if (year.HasValue)
            query.Add($"year={year.Value}");
        if (month.HasValue)
            query.Add($"month={month.Value}");
        var qs = query.Count > 0 ? "?" + string.Join("&", query) : "";

        return await BillingClient.GetFromJsonAsync<List<BillingPeriodJson>>(
                   $"/api/billing/periods{qs}",
                   JsonOptions,
                   cancellationToken)
               ?? [];
    }

    private async Task<Dictionary<Guid, RouteJson>> FetchRoutesAsync(CancellationToken cancellationToken)
    {
        var page = 1;
        const int pageSize = 100;
        var all = new List<RouteJson>();

        while (true)
        {
            var pageResult = await RouteClient.GetFromJsonAsync<PagedRoutesJson>(
                $"/api/routes?page={page}&pageSize={pageSize}",
                JsonOptions,
                cancellationToken);
            if (pageResult?.Items is null || pageResult.Items.Count == 0)
                break;

            all.AddRange(pageResult.Items);
            if (all.Count >= pageResult.TotalCount)
                break;
            page++;
        }

        return all.ToDictionary(r => r.Id);
    }

    private async Task<Dictionary<Guid, string>> FetchSupplierNamesAsync(CancellationToken cancellationToken)
    {
        var suppliers = await VehicleClient.GetFromJsonAsync<List<SupplierJson>>(
            "/api/vehicles/suppliers",
            JsonOptions,
            cancellationToken) ?? [];
        return suppliers.ToDictionary(s => s.Id, s => s.Name);
    }

    private static decimal PercentChange(decimal previous, decimal current) =>
        previous == 0 ? (current == 0 ? 0 : 100) : Math.Round((current - previous) / previous * 100, 2);

    private sealed record BillingPeriodJson(
        Guid Id,
        int Year,
        int Month,
        string Status,
        decimal TotalCostVnd,
        Guid SupplierId);

    private sealed record BillingPeriodDetailJson(
        Guid Id,
        int Year,
        int Month,
        string Status,
        decimal TotalCostVnd,
        Guid SupplierId,
        List<BillingLineJson>? Lines);

    private sealed record BillingLineJson(
        Guid Id,
        Guid RouteId,
        Guid VehicleId,
        DateOnly TripDate,
        string RouteType,
        decimal DistanceKm,
        decimal LineCostVnd);

    private sealed record TripScheduleJson(Guid Id, Guid RouteId, DateTimeOffset ScheduledAt, string? Notes, bool IsActive);

    private sealed record PagedRoutesJson(List<RouteJson> Items, int Page, int PageSize, int TotalCount);

    private sealed record RouteJson(Guid Id, string Name, string RouteType, decimal DistanceKm, DateTimeOffset CreatedAt);

    private sealed record SupplierJson(Guid Id, string Name, string ContractNo, decimal FuelAdjustmentCoefficient);
}
