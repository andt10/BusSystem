using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Application.Abstractions;
using NotificationService.Infrastructure.Options;

namespace NotificationService.Infrastructure.Alerts;

public interface IBookingAlertSource
{
    Task<IReadOnlyList<InAppAlertItem>> GetAlertsAsync(CancellationToken cancellationToken = default);
}

public sealed class BookingAlertSource(
    IHttpClientFactory httpClientFactory,
    IOptions<AlertOptions> options,
    ILogger<BookingAlertSource> logger) : IBookingAlertSource
{
    public async Task<IReadOnlyList<InAppAlertItem>> GetAlertsAsync(CancellationToken cancellationToken = default)
    {
        var alerts = new List<InAppAlertItem>();
        var booking = options.Value.Booking;

        if (!string.IsNullOrWhiteSpace(booking.BookingServiceUrl))
        {
            try
            {
                var client = httpClientFactory.CreateClient("BookingAlerts");
                var response = await client.GetFromJsonAsync<PendingBookingAlertsResponse>(
                    booking.BookingServiceUrl,
                    cancellationToken);

                if (response?.Items is { Count: > 0 })
                {
                    alerts.AddRange(response.Items.Select(MapBooking));
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to fetch pending booking alerts");
            }
        }

        if (alerts.Count == 0 && booking.DemoItems.Length > 0)
        {
            alerts.AddRange(booking.DemoItems.Select(d => new InAppAlertItem(
                d.ReferenceKey,
                d.Title,
                d.Body,
                "Booking",
                ParseUserId(d.RecipientUserId))));
        }

        return alerts;
    }

    private static InAppAlertItem MapBooking(PendingBookingAlertDto dto) =>
        new(
            $"booking:{dto.BookingId}",
            $"Booking chưa xác nhận: {dto.ReferenceCode}",
            $"Yêu cầu {dto.ReferenceCode} đang chờ xác nhận hơn {dto.HoursPending} giờ (tạo lúc {dto.CreatedAt:dd/MM/yyyy HH:mm}).",
            "Booking");

    private static Guid? ParseUserId(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;
}
