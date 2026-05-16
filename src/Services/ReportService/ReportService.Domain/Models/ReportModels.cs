namespace ReportService.Domain.Models;

public sealed record VehicleUsageRow(
    Guid VehicleId,
    int TripCount,
    decimal TotalDistanceKm,
    decimal TotalCostVnd);

public sealed record VehicleUsageReport(DateOnly From, DateOnly To, IReadOnlyList<VehicleUsageRow> Items);

public sealed record BookingSummaryByRouteTypeRow(string RouteType, int TripCount, decimal TotalCostVnd);

public sealed record BookingSummaryReport(
    int? Year,
    int? Month,
    int TotalTrips,
    decimal TotalCostVnd,
    IReadOnlyList<BookingSummaryByRouteTypeRow> ByRouteType,
    int ScheduledTripCount);

public sealed record CostBySupplierItemRow(
    Guid SupplierId,
    string SupplierName,
    decimal TotalCostVnd,
    int PeriodCount);

public sealed record CostBySupplierReport(int? Year, int? Month, IReadOnlyList<CostBySupplierItemRow> Items);

public sealed record CostByRouteItemRow(
    Guid RouteId,
    string RouteName,
    string RouteType,
    int TripCount,
    decimal TotalCostVnd);

public sealed record CostByRouteReport(int? Year, int? Month, IReadOnlyList<CostByRouteItemRow> Items);

public sealed record VehicleTypeDemandItemRow(string RouteType, int TripCount, decimal TotalCostVnd);

public sealed record VehicleTypeDemandReport(
    int? Year,
    int? Month,
    IReadOnlyList<VehicleTypeDemandItemRow> Items,
    string Note);

public sealed record TopRouteItemRow(
    Guid RouteId,
    string RouteName,
    string RouteType,
    int TripCount,
    decimal TotalCostVnd);

public sealed record TopRoutesReport(int? Year, int? Month, int Limit, IReadOnlyList<TopRouteItemRow> Items);

public sealed record MonthlySummaryItemRow(
    int Month,
    int TripCount,
    decimal TotalCostVnd,
    int BillingPeriodCount);

public sealed record MonthlySummaryReport(int Year, IReadOnlyList<MonthlySummaryItemRow> Months);

public sealed record AnnualSummaryYearRow(int Year, int TripCount, decimal TotalCostVnd, int BillingPeriodCount);

public sealed record AnnualSummaryComparisonRow(
    int TripCountDelta,
    decimal TripCountPercentChange,
    decimal TotalCostDeltaVnd,
    decimal TotalCostPercentChange);

public sealed record AnnualSummaryReport(
    int CurrentYear,
    int PreviousYear,
    AnnualSummaryYearRow Current,
    AnnualSummaryYearRow Previous,
    AnnualSummaryComparisonRow Comparison);
