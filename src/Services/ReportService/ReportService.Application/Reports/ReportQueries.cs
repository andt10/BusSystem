using MediatR;
using ReportService.Application.Abstractions;
using ReportService.Domain.Models;

namespace ReportService.Application.Reports;

public sealed record GetVehicleUsageReportQuery(DateOnly? From, DateOnly? To) : IRequest<VehicleUsageReport>;

public sealed record GetBookingSummaryReportQuery(int? Year, int? Month) : IRequest<BookingSummaryReport>;

public sealed record GetCostBySupplierReportQuery(int? Year, int? Month) : IRequest<CostBySupplierReport>;

public sealed record GetCostByRouteReportQuery(int? Year, int? Month) : IRequest<CostByRouteReport>;

public sealed record GetVehicleTypeDemandReportQuery(int? Year, int? Month) : IRequest<VehicleTypeDemandReport>;

public sealed record GetTopRoutesReportQuery(int? Year, int? Month, int Limit = 10) : IRequest<TopRoutesReport>;

public sealed record GetMonthlySummaryReportQuery(int Year) : IRequest<MonthlySummaryReport>;

public sealed record GetAnnualSummaryReportQuery(int? Year) : IRequest<AnnualSummaryReport>;

public sealed record ExportVehicleUsageQuery(string Format, DateOnly? From, DateOnly? To) : IRequest<ExportFileResult>;

public sealed record ExportBookingsQuery(string Format, int? Year) : IRequest<ExportFileResult>;

public sealed record ExportCostQuery(string Format, int Year) : IRequest<ExportFileResult>;

public sealed record ExportAnnualQuery(string Format, int Year) : IRequest<ExportFileResult>;

public sealed record ExportFileResult(byte[] Content, string ContentType, string FileName);

public sealed class GetVehicleUsageReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetVehicleUsageReportQuery, VehicleUsageReport>
{
    public async Task<VehicleUsageReport> Handle(GetVehicleUsageReportQuery request, CancellationToken cancellationToken)
    {
        var end = request.To ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var start = request.From ?? end.AddMonths(-1);
        return await data.GetVehicleUsageAsync(start, end, cancellationToken);
    }
}

public sealed class GetBookingSummaryReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetBookingSummaryReportQuery, BookingSummaryReport>
{
    public Task<BookingSummaryReport> Handle(GetBookingSummaryReportQuery request, CancellationToken cancellationToken) =>
        data.GetBookingSummaryAsync(request.Year, request.Month, cancellationToken);
}

public sealed class GetCostBySupplierReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetCostBySupplierReportQuery, CostBySupplierReport>
{
    public Task<CostBySupplierReport> Handle(GetCostBySupplierReportQuery request, CancellationToken cancellationToken) =>
        data.GetCostBySupplierAsync(request.Year, request.Month, cancellationToken);
}

public sealed class GetCostByRouteReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetCostByRouteReportQuery, CostByRouteReport>
{
    public Task<CostByRouteReport> Handle(GetCostByRouteReportQuery request, CancellationToken cancellationToken) =>
        data.GetCostByRouteAsync(request.Year, request.Month, cancellationToken);
}

public sealed class GetVehicleTypeDemandReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetVehicleTypeDemandReportQuery, VehicleTypeDemandReport>
{
    public Task<VehicleTypeDemandReport> Handle(GetVehicleTypeDemandReportQuery request, CancellationToken cancellationToken) =>
        data.GetVehicleTypeDemandAsync(request.Year, request.Month, cancellationToken);
}

public sealed class GetTopRoutesReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetTopRoutesReportQuery, TopRoutesReport>
{
    public Task<TopRoutesReport> Handle(GetTopRoutesReportQuery request, CancellationToken cancellationToken) =>
        data.GetTopRoutesAsync(request.Year, request.Month, request.Limit, cancellationToken);
}

public sealed class GetMonthlySummaryReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetMonthlySummaryReportQuery, MonthlySummaryReport>
{
    public Task<MonthlySummaryReport> Handle(GetMonthlySummaryReportQuery request, CancellationToken cancellationToken) =>
        data.GetMonthlySummaryAsync(request.Year, cancellationToken);
}

public sealed class GetAnnualSummaryReportQueryHandler(IReportDataProvider data)
    : IRequestHandler<GetAnnualSummaryReportQuery, AnnualSummaryReport>
{
    public Task<AnnualSummaryReport> Handle(GetAnnualSummaryReportQuery request, CancellationToken cancellationToken) =>
        data.GetAnnualSummaryAsync(request.Year, cancellationToken);
}

public sealed class ExportVehicleUsageQueryHandler(IReportDataProvider data, IReportFileExporter exporter)
    : IRequestHandler<ExportVehicleUsageQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportVehicleUsageQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only xlsx is supported for vehicle-usage export.");

        var end = request.To ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var start = request.From ?? end.AddMonths(-1);
        var report = await data.GetVehicleUsageAsync(start, end, cancellationToken);
        var bytes = exporter.BuildVehicleUsageWorkbook(report);
        var suffix = DateTime.UtcNow.ToString("yyyyMMdd");
        return new ExportFileResult(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"vehicle-usage-{suffix}.xlsx");
    }
}

public sealed class ExportBookingsQueryHandler(IReportDataProvider data, IReportFileExporter exporter)
    : IRequestHandler<ExportBookingsQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportBookingsQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only xlsx is supported for bookings export.");

        var report = await data.GetBookingSummaryAsync(request.Year, null, cancellationToken);
        var bytes = exporter.BuildBookingSummaryWorkbook(report);
        return new ExportFileResult(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"bookings-summary-{request.Year ?? DateTime.UtcNow.Year}.xlsx");
    }
}

public sealed class ExportCostQueryHandler(IReportDataProvider data, IReportFileExporter exporter)
    : IRequestHandler<ExportCostQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportCostQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only xlsx is supported for cost export.");

        var report = await data.GetCostBySupplierAsync(request.Year, null, cancellationToken);
        var bytes = exporter.BuildCostWorkbook(report);
        return new ExportFileResult(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"cost-by-supplier-{request.Year}.xlsx");
    }
}

public sealed class ExportAnnualQueryHandler(IReportDataProvider data, IReportFileExporter exporter)
    : IRequestHandler<ExportAnnualQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportAnnualQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only pdf is supported for annual export.");

        var report = await data.GetAnnualSummaryAsync(request.Year, cancellationToken);
        var bytes = exporter.BuildAnnualPdf(report);
        return new ExportFileResult(bytes, "application/pdf", $"annual-summary-{request.Year}.pdf");
    }
}
