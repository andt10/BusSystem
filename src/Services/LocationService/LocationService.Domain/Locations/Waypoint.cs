namespace LocationService.Domain.Locations;

public sealed class Waypoint
{
    private Waypoint()
    {
    }

    public Guid Id { get; private set; }
    public Guid PickupPointId { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public int Sequence { get; private set; }

    public static Waypoint Create(Guid pickupPointId, double latitude, double longitude, int sequence) =>
        new()
        {
            Id = Guid.NewGuid(),
            PickupPointId = pickupPointId,
            Latitude = latitude,
            Longitude = longitude,
            Sequence = sequence
        };

    public void Update(double latitude, double longitude, int sequence)
    {
        Latitude = latitude;
        Longitude = longitude;
        Sequence = sequence;
    }
}
