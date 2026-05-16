using LocationService.Domain.Locations;
using Microsoft.EntityFrameworkCore;

namespace LocationService.Infrastructure.Persistence;

public sealed class LocationRepository(LocationDbContext db) : ILocationRepository
{
    public async Task AddDistrictAsync(District district, CancellationToken cancellationToken = default) =>
        await db.Districts.AddAsync(district, cancellationToken);


    public Task<District?> GetDistrictByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Districts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> DeleteDistrictAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var district = await db.Districts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (district is null)
            return false;

        var pickupPoints = await db.PickupPoints.Where(x => x.DistrictId == id).ToListAsync(cancellationToken);
        if (pickupPoints.Count > 0)
        {
            var pickupIds = pickupPoints.Select(x => x.Id).ToList();
            var waypoints = await db.Waypoints.Where(x => pickupIds.Contains(x.PickupPointId)).ToListAsync(cancellationToken);
            if (waypoints.Count > 0)
                db.Waypoints.RemoveRange(waypoints);

            db.PickupPoints.RemoveRange(pickupPoints);
        }

        db.Districts.Remove(district);
        return true;
    }

    public async Task AddPickupPointAsync(PickupPoint point, CancellationToken cancellationToken = default) =>
        await db.PickupPoints.AddAsync(point, cancellationToken);

    public Task<PickupPoint?> GetPickupPointByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.PickupPoints.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> DeletePickupPointAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var point = await db.PickupPoints.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (point is null)
            return false;

        var waypoints = await db.Waypoints.Where(x => x.PickupPointId == id).ToListAsync(cancellationToken);
        if (waypoints.Count > 0)
            db.Waypoints.RemoveRange(waypoints);

        db.PickupPoints.Remove(point);
        return true;
    }

    public async Task AddWaypointAsync(Waypoint waypoint, CancellationToken cancellationToken = default) =>
        await db.Waypoints.AddAsync(waypoint, cancellationToken);

    public Task<Waypoint?> GetWaypointByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Waypoints.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> DeleteWaypointAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var waypoint = await db.Waypoints.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (waypoint is null)
            return false;

        db.Waypoints.Remove(waypoint);
        return true;
    }

  

    public async Task<IReadOnlyList<District>> ListDistrictsAsync(CancellationToken cancellationToken = default) =>
        await db.Districts.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PickupPoint>> ListPickupPointsAsync(
        Guid? districtId,
        CancellationToken cancellationToken = default)
    {
        var q = db.PickupPoints.AsNoTracking().AsQueryable();
        if (districtId is not null)
            q = q.Where(p => p.DistrictId == districtId);
        return await q.OrderBy(x => x.Name).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Waypoint>> ListWaypointsAsync(Guid pickupPointId, CancellationToken cancellationToken = default) =>
        await db.Waypoints.AsNoTracking()
            .Where(w => w.PickupPointId == pickupPointId)
            .OrderBy(w => w.Sequence)
            .ToListAsync(cancellationToken);
}
