namespace BookingService.Application.UsageHistory;

public interface IUsageHistoryExporter
{
    Task<byte[]> ExportExcelAsync(IReadOnlyList<UsageHistoryItemDto> items, CancellationToken cancellationToken = default);
    Task<byte[]> ExportPdfAsync(IReadOnlyList<UsageHistoryItemDto> items, CancellationToken cancellationToken = default);
}
