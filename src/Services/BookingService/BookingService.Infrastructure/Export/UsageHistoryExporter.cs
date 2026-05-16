using BookingService.Application.UsageHistory;
using Bus.BuildingBlocks.Contracts.Enums;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BookingService.Infrastructure.Export;

public sealed class UsageHistoryExporter : IUsageHistoryExporter
{
    static UsageHistoryExporter()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public Task<byte[]> ExportExcelAsync(IReadOnlyList<UsageHistoryItemDto> items, CancellationToken cancellationToken = default)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Lich su su dung");

        var headers = new[]
        {
            "Ngày đi", "Tuyến", "Loại tuyến", "Trạng thái", "Loại xe", "Biển số", "Tài xế",
            "Số khách", "Giá (VND)", "Hoàn thành"
        };

        for (var c = 0; c < headers.Length; c++)
            sheet.Cell(1, c + 1).Value = headers[c];

        sheet.Row(1).Style.Font.Bold = true;
        sheet.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;

        var row = 2;
        foreach (var item in items)
        {
            sheet.Cell(row, 1).Value = item.TripDate.ToString("dd/MM/yyyy");
            sheet.Cell(row, 2).Value = item.RouteName;
            sheet.Cell(row, 3).Value = item.RouteType;
            sheet.Cell(row, 4).Value = StatusLabel(item.Status);
            sheet.Cell(row, 5).Value = item.RequestedVehicleType.ToString();
            sheet.Cell(row, 6).Value = item.AssignedVehiclePlate ?? "";
            sheet.Cell(row, 7).Value = item.DriverName ?? "";
            sheet.Cell(row, 8).Value = item.PassengerCount;
            sheet.Cell(row, 9).Value = item.PriceVnd ?? 0;
            sheet.Cell(row, 10).Value = item.CompletedAt?.ToString("dd/MM/yyyy HH:mm") ?? "";
            row++;
        }

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return Task.FromResult(stream.ToArray());
    }

    public Task<byte[]> ExportPdfAsync(IReadOnlyList<UsageHistoryItemDto> items, CancellationToken cancellationToken = default)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(col =>
                {
                    col.Item().Text("BusSystem — Lịch sử sử dụng xe").Bold().FontSize(14);
                    col.Item().Text($"Xuất lúc: {DateTimeOffset.Now:dd/MM/yyyy HH:mm}").FontSize(8);
                });

                page.Content().PaddingVertical(12).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1.1f);
                        columns.RelativeColumn(2.2f);
                        columns.RelativeColumn(1f);
                        columns.RelativeColumn(1.1f);
                        columns.RelativeColumn(1f);
                        columns.RelativeColumn(1f);
                        columns.RelativeColumn(1.2f);
                        columns.RelativeColumn(0.7f);
                        columns.RelativeColumn(1.1f);
                    });

                    table.Header(header =>
                    {
                        static void HeaderCell(IContainer cell, string text) =>
                            cell.Background(Colors.Grey.Lighten2).Padding(4).Text(text).Bold();

                        HeaderCell(header.Cell(), "Ngày đi");
                        HeaderCell(header.Cell(), "Tuyến");
                        HeaderCell(header.Cell(), "Loại");
                        HeaderCell(header.Cell(), "Trạng thái");
                        HeaderCell(header.Cell(), "Biển số");
                        HeaderCell(header.Cell(), "Tài xế");
                        HeaderCell(header.Cell(), "Loại xe");
                        HeaderCell(header.Cell(), "KH");
                        HeaderCell(header.Cell(), "Giá (VND)");
                    });

                    foreach (var item in items)
                    {
                        table.Cell().Padding(3).Text(item.TripDate.ToString("dd/MM/yy"));
                        table.Cell().Padding(3).Text(item.RouteName);
                        table.Cell().Padding(3).Text(item.RouteType);
                        table.Cell().Padding(3).Text(StatusLabel(item.Status));
                        table.Cell().Padding(3).Text(item.AssignedVehiclePlate ?? "—");
                        table.Cell().Padding(3).Text(item.DriverName ?? "—");
                        table.Cell().Padding(3).Text(item.RequestedVehicleType.ToString());
                        table.Cell().Padding(3).Text(item.PassengerCount.ToString());
                        table.Cell().Padding(3).AlignRight().Text(item.PriceVnd?.ToString("N0") ?? "—");
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Trang ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        });

        return Task.FromResult(document.GeneratePdf());
    }

    private static string StatusLabel(BookingStatus status) => status switch
    {
        BookingStatus.Pending => "Chờ xử lý",
        BookingStatus.Confirmed => "Đã xác nhận",
        BookingStatus.InProgress => "Đang chạy",
        BookingStatus.Completed => "Hoàn thành",
        BookingStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };
}
