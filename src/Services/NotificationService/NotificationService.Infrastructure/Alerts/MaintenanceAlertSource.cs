using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Application.Abstractions;
using NotificationService.Infrastructure.Options;

namespace NotificationService.Infrastructure.Alerts;

public interface IMaintenanceAlertSource
{
    Task<IReadOnlyList<InAppAlertItem>> GetAlertsAsync(CancellationToken cancellationToken = default);
}

public sealed class MaintenanceAlertSource(
    IHttpClientFactory httpClientFactory,
    IOptions<AlertOptions> options,
    ILogger<MaintenanceAlertSource> logger) : IMaintenanceAlertSource
{
    public async Task<IReadOnlyList<InAppAlertItem>> GetAlertsAsync(CancellationToken cancellationToken = default)
    {
        var alerts = new List<InAppAlertItem>();
        var maintenance = options.Value.Maintenance;

        if (!string.IsNullOrWhiteSpace(maintenance.VehicleServiceUrl))
        {
            try
            {
                var client = httpClientFactory.CreateClient("VehicleAlerts");
                var response = await client.GetFromJsonAsync<MaintenanceDueAlertsResponse>(
                    maintenance.VehicleServiceUrl,
                    cancellationToken);

                if (response?.Items is { Count: > 0 })
                {
                    alerts.AddRange(response.Items.Select(MapMaintenance));
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to fetch maintenance alerts from VehicleService");
            }
        }

        if (alerts.Count == 0 && maintenance.DemoItems.Length > 0)
        {
            alerts.AddRange(maintenance.DemoItems.Select(d => new InAppAlertItem(
                d.ReferenceKey,
                d.Title,
                d.Body,
                "Maintenance",
                ParseUserId(d.RecipientUserId))));
        }

        return alerts;
    }

    private static InAppAlertItem MapMaintenance(MaintenanceDueAlertDto dto)
    {
        var due = dto.NextDueDate?.ToString("dd/MM/yyyy") ?? "chưa xác định";
        return new InAppAlertItem(
            $"maintenance:{dto.VehicleId}",
            $"Bảo dưỡng xe {dto.LicensePlate}",
            $"Xe {dto.LicensePlate} — mức {dto.AlertLevel}, hạn bảo dưỡng: {due}.",
            "Maintenance");
    }

    private static Guid? ParseUserId(string? value) =>
        Guid.TryParse(value, out var id) ? id : null;
}
