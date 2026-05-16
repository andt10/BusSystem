using BillingService.Application.Billing.GetBillingPeriod;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BillingService.Application.Export;

public static class BillingPeriodPdfExporter
{
    static BillingPeriodPdfExporter()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public static byte[] Build(BillingPeriodDetailDto period)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(32);
                page.Header().Column(col =>
                {
                    col.Item().Text("BusSystem").Bold().FontSize(18);
                    col.Item().Text($"Kỳ thanh toán {period.Month}/{period.Year}").FontSize(14);
                    col.Item().Text($"Trạng thái: {period.Status}").FontSize(11);
                    col.Item().PaddingTop(8).LineHorizontal(1);
                });

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Item().Text($"Supplier: {period.SupplierId}");
                    col.Item().Text($"Tổng chi phí: {period.TotalCostVnd:N0} VND").Bold();

                    col.Item().PaddingTop(12).Text("Chi tiết dòng chuyến").Bold();
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                            c.ConstantColumn(70);
                            c.RelativeColumn();
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });
                        table.Header(h =>
                        {
                            h.Cell().Text("Route").Bold();
                            h.Cell().Text("Vehicle").Bold();
                            h.Cell().Text("Ngày").Bold();
                            h.Cell().Text("Loại").Bold();
                            h.Cell().Text("Km").Bold();
                            h.Cell().Text("Chi phí").Bold();
                        });
                        foreach (var line in period.Lines)
                        {
                            table.Cell().Text(line.RouteId.ToString());
                            table.Cell().Text(line.VehicleId.ToString());
                            table.Cell().Text(line.TripDate.ToString("yyyy-MM-dd"));
                            table.Cell().Text(line.RouteType);
                            table.Cell().Text(line.DistanceKm.ToString("N2"));
                            table.Cell().Text(line.LineCostVnd.ToString("N0"));
                        }
                    });

                    col.Item().PaddingTop(16).AlignRight().Text($"Tổng cộng: {period.TotalCostVnd:N0} VND").Bold().FontSize(12);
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
}
