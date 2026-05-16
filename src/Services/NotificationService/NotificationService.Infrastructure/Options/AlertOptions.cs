namespace NotificationService.Infrastructure.Options;

public sealed class AlertOptions
{
    public const string SectionName = "Alerts";

    public string[] AdminUserIds { get; init; } = [];
    public MaintenanceAlertSourceOptions Maintenance { get; init; } = new();
    public BookingAlertSourceOptions Booking { get; init; } = new();
}

public sealed class MaintenanceAlertSourceOptions
{
    public string? VehicleServiceUrl { get; init; }
    public DemoAlertOptions[] DemoItems { get; init; } = [];
}

public sealed class BookingAlertSourceOptions
{
    public string? BookingServiceUrl { get; init; }
    public DemoAlertOptions[] DemoItems { get; init; } = [];
}

public sealed class DemoAlertOptions
{
    public string? RecipientUserId { get; init; }
    public string ReferenceKey { get; init; } = "";
    public string Title { get; init; } = "";
    public string Body { get; init; } = "";
}
