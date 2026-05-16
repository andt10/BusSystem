namespace NotificationService.Infrastructure.Alerts;

internal sealed record MaintenanceDueAlertDto(
    Guid VehicleId,
    string LicensePlate,
    string AlertLevel,
    DateOnly? NextDueDate);

internal sealed record PendingBookingAlertDto(
    Guid BookingId,
    string ReferenceCode,
    DateTimeOffset CreatedAt,
    int HoursPending);

internal sealed record MaintenanceDueAlertsResponse(IReadOnlyList<MaintenanceDueAlertDto> Items);

internal sealed record PendingBookingAlertsResponse(IReadOnlyList<PendingBookingAlertDto> Items);
