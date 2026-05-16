using VehicleService.Domain.Fleet;

namespace VehicleService.Application.Fleet;

public sealed record VehicleFeatureDto(Guid Id, string Code, string Name);

public sealed record VehicleDto(
    Guid Id,
    string PlateNumber,
    int YearOfManufacture,
    int Capacity,
    VehicleStatus Status,
    Guid CategoryId,
    string CategoryName,
    Guid SupplierId,
    string SupplierName,
    string? ImagePath,
    IReadOnlyList<Guid> FeatureIds,
    IReadOnlyList<string> FeatureNames,
    DateOnly? LastMaintenanceDate,
    DateOnly? NextMaintenanceDue,
    MaintenanceAlertLevel MaintenanceAlert);

public sealed record AvailableVehicleDto(
    Guid Id,
    string PlateNumber,
    int Capacity,
    Guid CategoryId,
    string CategoryCode,
    string CategoryName);

public static class FleetMapping
{
    public static VehicleFeatureDto ToFeatureDto(VehicleFeature f) => new(f.Id, f.Code, f.Name);

    public static VehicleDto ToDto(
        Vehicle vehicle,
        string categoryName,
        string supplierName,
        IReadOnlyList<string> featureNames,
        DateOnly? lastMaintenanceDate,
        DateOnly? nextMaintenanceDue,
        MaintenanceAlertLevel maintenanceAlert) =>
        new(
            vehicle.Id,
            vehicle.PlateNumber,
            vehicle.YearOfManufacture,
            vehicle.Capacity,
            vehicle.Status,
            vehicle.CategoryId,
            categoryName,
            vehicle.SupplierId,
            supplierName,
            vehicle.ImagePath,
            vehicle.FeatureIds.ToList(),
            featureNames,
            lastMaintenanceDate,
            nextMaintenanceDue,
            maintenanceAlert);

    public static AvailableVehicleDto ToAvailableDto(Vehicle vehicle, VehicleCategory category) =>
        new(vehicle.Id, vehicle.PlateNumber, vehicle.Capacity, category.Id, category.Code, category.Name);
}
