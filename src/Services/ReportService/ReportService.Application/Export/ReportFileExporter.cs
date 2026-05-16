using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ReportService.Application.Abstractions;
using ReportService.Domain.Models;

namespace ReportService.Application.Export;

public sealed class ReportFileExporter : IReportFileExporter
{
    public ReportFileExporter()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] BuildVehicleUsageWorkbook(VehicleUsageReport report)
    {
        using var wb = new XLWorkbook();
        var summary = wb.Worksheets.Add("Summary");
        summary.Cell(1, 1).Value = "Báo cáo sử dụng xe";
        summary.Cell(2, 1).Value = "Từ";
        summary.Cell(2, 2).Value = report.From.ToString("yyyy-MM-dd");
        summary.Cell(3, 1).Value = "Đến";
        summary.Cell(3, 2).Value = report.To.ToString("yyyy-MM-dd");
        summary.Cell(4, 1).Value = "Tổng xe";
        summary.Cell(4, 2).Value = report.Items.Count;
        summary.Cell(5, 1).Value = "Tổng km";
        summary.Cell(5, 2).Value = report.Items.Sum(r => r.TotalDistanceKm);
        summary.Cell(6, 1).Value = "Tổng chi phí (VND)";
        summary.Cell(6, 2).Value = report.Items.Sum(r => r.TotalCostVnd);

        WriteVehicleRows(wb.Worksheets.Add("Detail"), report.Items);
        WriteVehicleRows(wb.Worksheets.Add("Chart data"), report.Items);

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] BuildBookingSummaryWorkbook(BookingSummaryReport report)
    {
        using var wb = new XLWorkbook();
        var summary = wb.Worksheets.Add("Summary");
        summary.Cell(1, 1).Value = "Tổng hợp booking / lịch chạy";
        summary.Cell(2, 1).Value = "Năm";
        summary.Cell(2, 2).Value = report.Year?.ToString() ?? "Tất cả";
        summary.Cell(3, 1).Value = "Tổng chuyến (billing lines)";
        summary.Cell(3, 2).Value = report.TotalTrips;
        summary.Cell(4, 1).Value = "Lịch đã lên";
        summary.Cell(4, 2).Value = report.ScheduledTripCount;

        var detail = wb.Worksheets.Add("Detail");
        detail.Cell(1, 1).Value = "Loại tuyến";
        detail.Cell(1, 2).Value = "Số chuyến";
        detail.Cell(1, 3).Value = "Chi phí (VND)";
        var rowIdx = 2;
        foreach (var r in report.ByRouteType)
        {
            detail.Cell(rowIdx, 1).Value = r.RouteType;
            detail.Cell(rowIdx, 2).Value = r.TripCount;
            detail.Cell(rowIdx, 3).Value = r.TotalCostVnd;
            rowIdx++;
        }

        var chartData = wb.Worksheets.Add("Chart data");
        chartData.Cell(1, 1).Value = "RouteType";
        chartData.Cell(1, 2).Value = "TripCount";
        rowIdx = 2;
        foreach (var r in report.ByRouteType)
        {
            chartData.Cell(rowIdx, 1).Value = r.RouteType;
            chartData.Cell(rowIdx, 2).Value = r.TripCount;
            rowIdx++;
        }

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] BuildCostWorkbook(CostBySupplierReport report)
    {
        using var wb = new XLWorkbook();
        var summary = wb.Worksheets.Add("Summary");
        summary.Cell(1, 1).Value = "Chi phí theo NCC";
        summary.Cell(2, 1).Value = "Năm";
        summary.Cell(2, 2).Value = report.Year?.ToString() ?? "Tất cả";
        summary.Cell(3, 1).Value = "Tổng chi phí (VND)";
        summary.Cell(3, 2).Value = report.Items.Sum(r => r.TotalCostVnd);

        var detail = wb.Worksheets.Add("Detail");
        detail.Cell(1, 1).Value = "Supplier";
        detail.Cell(1, 2).Value = "Tổng (VND)";
        detail.Cell(1, 3).Value = "Số kỳ";
        var rowIdx = 2;
        foreach (var r in report.Items)
        {
            detail.Cell(rowIdx, 1).Value = r.SupplierName;
            detail.Cell(rowIdx, 2).Value = r.TotalCostVnd;
            detail.Cell(rowIdx, 3).Value = r.PeriodCount;
            rowIdx++;
        }

        var chartData = wb.Worksheets.Add("Chart data");
        chartData.Cell(1, 1).Value = "Supplier";
        chartData.Cell(1, 2).Value = "TotalCostVnd";
        rowIdx = 2;
        foreach (var r in report.Items)
        {
            chartData.Cell(rowIdx, 1).Value = r.SupplierName;
            chartData.Cell(rowIdx, 2).Value = r.TotalCostVnd;
            rowIdx++;
        }

        using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] BuildAnnualPdf(AnnualSummaryReport report)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(32);
                page.Header().Column(col =>
                {
                    col.Item().Text("BusSystem").Bold().FontSize(18);
                    col.Item().Text($"Báo cáo năm {report.CurrentYear}").FontSize(14);
                    col.Item().PaddingTop(8).LineHorizontal(1);
                });

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().Text($"Năm {report.Current.Year}: {report.Current.TotalCostVnd:N0} VND — {report.Current.TripCount} chuyến");
                    col.Item().Text(
                        $"Năm {report.Previous.Year}: {report.Previous.TotalCostVnd:N0} VND — {report.Previous.TripCount} chuyến");
                    col.Item().Text(
                        $"Thay đổi chi phí: {report.Comparison.TotalCostPercentChange}% ({report.Comparison.TotalCostDeltaVnd:N0} VND)");

                    col.Item().PaddingTop(12).Text("So sánh").Bold();
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });
                        table.Header(h =>
                        {
                            h.Cell().Text("Chỉ số").Bold();
                            h.Cell().Text(report.CurrentYear.ToString()).Bold();
                            h.Cell().Text(report.PreviousYear.ToString()).Bold();
                        });
                        table.Cell().Text("Số chuyến");
                        table.Cell().Text(report.Current.TripCount.ToString());
                        table.Cell().Text(report.Previous.TripCount.ToString());
                        table.Cell().Text("Chi phí (VND)");
                        table.Cell().Text(report.Current.TotalCostVnd.ToString("N0"));
                        table.Cell().Text(report.Previous.TotalCostVnd.ToString("N0"));
                        table.Cell().Text("Số kỳ billing");
                        table.Cell().Text(report.Current.BillingPeriodCount.ToString());
                        table.Cell().Text(report.Previous.BillingPeriodCount.ToString());
                    });
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Trang ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void WriteVehicleRows(IXLWorksheet sheet, IReadOnlyList<VehicleUsageRow> items)
    {
        sheet.Cell(1, 1).Value = "VehicleId";
        sheet.Cell(1, 2).Value = "Số chuyến";
        sheet.Cell(1, 3).Value = "Tổng km";
        sheet.Cell(1, 4).Value = "Tổng chi phí (VND)";
        var rowIdx = 2;
        foreach (var r in items)
        {
            sheet.Cell(rowIdx, 1).Value = r.VehicleId.ToString();
            sheet.Cell(rowIdx, 2).Value = r.TripCount;
            sheet.Cell(rowIdx, 3).Value = r.TotalDistanceKm;
            sheet.Cell(rowIdx, 4).Value = r.TotalCostVnd;
            rowIdx++;
        }
    }
}
