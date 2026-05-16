namespace VehicleService.Domain.Fleet;

public sealed class MaintenanceRecord
{
    private MaintenanceRecord()
    {
    }

    public Guid Id { get; private set; }
    public Guid VehicleId { get; private set; }
    public DateOnly ServiceDate { get; private set; }
    public MaintenanceType Type { get; private set; }
    public decimal CostVnd { get; private set; }
    public string? Notes { get; private set; }

    public static MaintenanceRecord Create(
        Guid vehicleId,
        DateOnly serviceDate,
        MaintenanceType type,
        decimal costVnd,
        string? notes,
        Guid? id = null)
    {
        if (vehicleId == Guid.Empty)
            throw new ArgumentException("Vehicle required", nameof(vehicleId));
        if (costVnd < 0)
            throw new ArgumentOutOfRangeException(nameof(costVnd));

        return new MaintenanceRecord
        {
            Id = id ?? Guid.NewGuid(),
            VehicleId = vehicleId,
            ServiceDate = serviceDate,
            Type = type,
            CostVnd = costVnd,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };
    }

    public void Update(DateOnly serviceDate, MaintenanceType type, decimal costVnd, string? notes)
    {
        if (costVnd < 0)
            throw new ArgumentOutOfRangeException(nameof(costVnd));

        ServiceDate = serviceDate;
        Type = type;
        CostVnd = costVnd;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
}
