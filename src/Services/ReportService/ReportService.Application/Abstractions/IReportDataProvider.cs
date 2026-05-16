using ReportService.Domain.Models;

namespace ReportService.Application.Abstractions;

public interface IReportDataProvider
{
    Task<VehicleUsageReport> GetVehicleUsageAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    Task<BookingSummaryReport> GetBookingSummaryAsync(int? year, int? month, CancellationToken cancellationToken = default);

    Task<CostBySupplierReport> GetCostBySupplierAsync(int? year, int? month, CancellationToken cancellationToken = default);

    Task<CostByRouteReport> GetCostByRouteAsync(int? year, int? month, CancellationToken cancellationToken = default);

    Task<VehicleTypeDemandReport> GetVehicleTypeDemandAsync(int? year, int? month, CancellationToken cancellationToken = default);

    Task<TopRoutesReport> GetTopRoutesAsync(int? year, int? month, int limit, CancellationToken cancellationToken = default);

    Task<MonthlySummaryReport> GetMonthlySummaryAsync(int year, CancellationToken cancellationToken = default);

    Task<AnnualSummaryReport> GetAnnualSummaryAsync(int? year, CancellationToken cancellationToken = default);
}
