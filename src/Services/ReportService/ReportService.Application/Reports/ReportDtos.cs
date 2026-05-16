namespace ReportService.Application.Reports;

public sealed record VehicleUsageReportDto(
    DateOnly From,
    DateOnly To,
    IReadOnlyList<VehicleUsageItemDto> Items);

public sealed record VehicleUsageItemDto(
    Guid VehicleId,
    int TripCount,
    decimal TotalDistanceKm,
    decimal TotalCostVnd);

public sealed record BookingSummaryReportDto(
    int? Year,
    int? Month,
    int TotalTrips,
    decimal TotalCostVnd,
    IReadOnlyList<BookingSummaryByRouteTypeDto> ByRouteType,
    int ScheduledTripCount);

public sealed record BookingSummaryByRouteTypeDto(string RouteType, int TripCount, decimal TotalCostVnd);

public sealed record CostBySupplierReportDto(
    int? Year,
    int? Month,
    IReadOnlyList<CostBySupplierItemDto> Items);

public sealed record CostBySupplierItemDto(Guid SupplierId, string SupplierName, decimal TotalCostVnd, int PeriodCount);

public sealed record CostByRouteReportDto(
    int? Year,
    int? Month,
    IReadOnlyList<CostByRouteItemDto> Items);

public sealed record CostByRouteItemDto(
    Guid RouteId,
    string RouteName,
    string RouteType,
    int TripCount,
    decimal TotalCostVnd);

public sealed record VehicleTypeDemandReportDto(
    int? Year,
    int? Month,
    IReadOnlyList<VehicleTypeDemandItemDto> Items,
    string Note);

public sealed record VehicleTypeDemandItemDto(string RouteType, int TripCount, decimal TotalCostVnd);

public sealed record TopRoutesReportDto(
    int? Year,
    int? Month,
    int Limit,
    IReadOnlyList<TopRouteItemDto> Items);

public sealed record TopRouteItemDto(
    Guid RouteId,
    string RouteName,
    string RouteType,
    int TripCount,
    decimal TotalCostVnd);

public sealed record MonthlySummaryReportDto(int Year, IReadOnlyList<MonthlySummaryItemDto> Months);

public sealed record MonthlySummaryItemDto(
    int Month,
    int TripCount,
    decimal TotalCostVnd,
    int BillingPeriodCount);

public sealed record AnnualSummaryReportDto(
    int CurrentYear,
    int PreviousYear,
    AnnualSummaryYearDto Current,
    AnnualSummaryYearDto Previous,
    AnnualSummaryComparisonDto Comparison);

public sealed record AnnualSummaryYearDto(int Year, int TripCount, decimal TotalCostVnd, int BillingPeriodCount);

public sealed record AnnualSummaryComparisonDto(
    int TripCountDelta,
    decimal TripCountPercentChange,
    decimal TotalCostDeltaVnd,
    decimal TotalCostPercentChange);
