using MediatR;
using ReportService.Application.Abstractions;
using ReportService.Application.Reports;

namespace ReportService.Application.Export;

public sealed record ExportVehicleUsageQuery(string Format, DateOnly? From, DateOnly? To) : IRequest<ExportFileResult>;

public sealed record ExportBookingsQuery(string Format, int? Year) : IRequest<ExportFileResult>;

public sealed record ExportCostQuery(string Format, int Year) : IRequest<ExportFileResult>;

public sealed record ExportAnnualQuery(string Format, int Year) : IRequest<ExportFileResult>;

public sealed record ExportFileResult(byte[] Content, string ContentType, string FileName);

public sealed class ExportVehicleUsageQueryHandler(ISender sender, IReportFileExporter exporter)
    : IRequestHandler<ExportVehicleUsageQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportVehicleUsageQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only xlsx is supported for vehicle-usage export.");

        var to = request.To ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var from = request.From ?? to.AddMonths(-1);
        var report = await sender.Send(new GetVehicleUsageReportQuery(from, to), cancellationToken);
        var bytes = exporter.BuildVehicleUsageWorkbook(report);
        return new ExportFileResult(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"vehicle-usage-{from:yyyyMMdd}-{to:yyyyMMdd}.xlsx");
    }
}

public sealed class ExportBookingsQueryHandler(ISender sender, IReportFileExporter exporter)
    : IRequestHandler<ExportBookingsQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportBookingsQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only xlsx is supported for bookings export.");

        var report = await sender.Send(new GetBookingSummaryReportQuery(request.Year, null), cancellationToken);
        var bytes = exporter.BuildBookingSummaryWorkbook(report);
        return new ExportFileResult(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"bookings-summary-{request.Year ?? DateTime.UtcNow.Year}.xlsx");
    }
}

public sealed class ExportCostQueryHandler(ISender sender, IReportFileExporter exporter)
    : IRequestHandler<ExportCostQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportCostQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only xlsx is supported for cost export.");

        var report = await sender.Send(new GetCostBySupplierReportQuery(request.Year, null), cancellationToken);
        var bytes = exporter.BuildCostWorkbook(report);
        return new ExportFileResult(
            bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"cost-by-supplier-{request.Year}.xlsx");
    }
}

public sealed class ExportAnnualQueryHandler(ISender sender, IReportFileExporter exporter)
    : IRequestHandler<ExportAnnualQuery, ExportFileResult>
{
    public async Task<ExportFileResult> Handle(ExportAnnualQuery request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Format, "pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only pdf is supported for annual export.");

        var report = await sender.Send(new GetAnnualSummaryReportQuery(request.Year), cancellationToken);
        var bytes = exporter.BuildAnnualPdf(report);
        return new ExportFileResult(bytes, "application/pdf", $"annual-summary-{request.Year}.pdf");
    }
}
