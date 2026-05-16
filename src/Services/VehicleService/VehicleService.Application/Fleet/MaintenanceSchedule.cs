namespace VehicleService.Application.Fleet;

public enum MaintenanceAlertLevel
{
    None = 0,
    DueSoon = 1,
    Overdue = 2
}

public static class MaintenanceSchedule
{
    public const int IntervalDays = 90;
    public const int DueSoonThresholdDays = 14;

    public static (DateOnly? NextDue, MaintenanceAlertLevel Alert) Evaluate(DateOnly? lastServiceDate, DateOnly today)
    {
        if (lastServiceDate is null)
            return (null, MaintenanceAlertLevel.DueSoon);

        var nextDue = lastServiceDate.Value.AddDays(IntervalDays);
        if (today > nextDue)
            return (nextDue, MaintenanceAlertLevel.Overdue);

        var daysUntilDue = nextDue.DayNumber - today.DayNumber;
        if (daysUntilDue <= DueSoonThresholdDays)
            return (nextDue, MaintenanceAlertLevel.DueSoon);

        return (nextDue, MaintenanceAlertLevel.None);
    }
}
