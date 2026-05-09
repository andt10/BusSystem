namespace LocationService.Domain.Locations;

public interface ILocationRepository
{
    Task AddDistrictAsync(District district, CancellationToken cancellationToken = default);
    Task<bool> DeleteDistrictAsync(Guid id, CancellationToken cancellationToken = default);


    Task AddPickupPointAsync(PickupPoint point, CancellationToken cancellationToken = default);
    Task AddWaypointAsync(Waypoint waypoint, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<District>> ListDistrictsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PickupPoint>> ListPickupPointsAsync(Guid? districtId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Waypoint>> ListWaypointsAsync(Guid pickupPointId, CancellationToken cancellationToken = default);
}
