using ReportService.Domain.Models;

namespace ReportService.Application.Abstractions;

public interface IReportFileExporter
{
    byte[] BuildVehicleUsageWorkbook(VehicleUsageReport report);

    byte[] BuildBookingSummaryWorkbook(BookingSummaryReport report);

    byte[] BuildCostWorkbook(CostBySupplierReport report);

    byte[] BuildAnnualPdf(AnnualSummaryReport report);
}
