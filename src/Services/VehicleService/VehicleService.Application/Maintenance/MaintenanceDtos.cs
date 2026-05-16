using VehicleService.Domain.Fleet;

namespace VehicleService.Application.Maintenance;

public sealed record MaintenanceRecordDto(
    Guid Id,
    Guid VehicleId,
    DateOnly ServiceDate,
    MaintenanceType Type,
    decimal CostVnd,
    string? Notes);

public static class MaintenanceMapping
{
    public static MaintenanceRecordDto ToDto(MaintenanceRecord r) =>
        new(r.Id, r.VehicleId, r.ServiceDate, r.Type, r.CostVnd, r.Notes);
}
