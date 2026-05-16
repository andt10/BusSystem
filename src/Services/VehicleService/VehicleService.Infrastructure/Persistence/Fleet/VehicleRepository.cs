using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence.Fleet;

public sealed class VehicleRepository(VehicleDbContext db) : IVehicleRepository
{
    public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default) =>
        await db.FleetVehicles.AddAsync(vehicle, cancellationToken);

    public async Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var vehicle = await db.FleetVehicles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (vehicle is null)
            return null;

        await LoadFeaturesAsync(vehicle, cancellationToken);
        return vehicle;
    }

    public async Task<Vehicle?> GetByPlateAsync(string plateNumber, CancellationToken cancellationToken = default)
    {
        var normalized = plateNumber.Trim().ToUpperInvariant();
        var vehicle = await db.FleetVehicles.FirstOrDefaultAsync(x => x.PlateNumber == normalized, cancellationToken);
        if (vehicle is null)
            return null;

        await LoadFeaturesAsync(vehicle, cancellationToken);
        return vehicle;
    }

    public async Task<IReadOnlyList<Vehicle>> ListAsync(
        Guid? categoryId,
        Guid? supplierId,
        VehicleStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = db.FleetVehicles.AsNoTracking().AsQueryable();
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);
        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);

        var vehicles = await query.OrderBy(x => x.PlateNumber).ToListAsync(cancellationToken);
        await LoadFeaturesForManyAsync(vehicles, cancellationToken);
        return vehicles;
    }

    public async Task<IReadOnlyList<Vehicle>> ListAvailableAsync(
        DateOnly date,
        Guid? categoryId,
        CancellationToken cancellationToken = default)
    {
        _ = date;
        var query = db.FleetVehicles.AsNoTracking()
            .Where(x => x.Status == VehicleStatus.Active);

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        var vehicles = await query.OrderBy(x => x.PlateNumber).ToListAsync(cancellationToken);
        await LoadFeaturesForManyAsync(vehicles, cancellationToken);
        return vehicles;
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.FleetVehicles.AnyAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var vehicle = await db.FleetVehicles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (vehicle is null)
            return false;

        var assignments = await db.VehicleFeatureAssignments.Where(x => x.VehicleId == id).ToListAsync(cancellationToken);
        if (assignments.Count > 0)
            db.VehicleFeatureAssignments.RemoveRange(assignments);

        db.FleetVehicles.Remove(vehicle);
        return true;
    }

    private async Task LoadFeaturesAsync(Vehicle vehicle, CancellationToken cancellationToken)
    {
        var ids = await db.VehicleFeatureAssignments.AsNoTracking()
            .Where(x => x.VehicleId == vehicle.Id)
            .Select(x => x.FeatureId)
            .ToListAsync(cancellationToken);
        vehicle.SetFeatures(ids);
    }

    private async Task LoadFeaturesForManyAsync(IReadOnlyList<Vehicle> vehicles, CancellationToken cancellationToken)
    {
        if (vehicles.Count == 0)
            return;

        var vehicleIds = vehicles.Select(v => v.Id).ToList();
        var assignments = await db.VehicleFeatureAssignments.AsNoTracking()
            .Where(x => vehicleIds.Contains(x.VehicleId))
            .ToListAsync(cancellationToken);

        var lookup = assignments.GroupBy(x => x.VehicleId).ToDictionary(g => g.Key, g => g.Select(x => x.FeatureId).ToList());
        foreach (var vehicle in vehicles)
            vehicle.SetFeatures(lookup.TryGetValue(vehicle.Id, out var ids) ? ids : []);
    }
}
