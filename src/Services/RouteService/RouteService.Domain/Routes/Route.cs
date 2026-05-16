namespace RouteService.Domain.Routes;

public sealed class Route
{
    private Route()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public RouteType RouteType { get; private set; }
    public decimal DistanceKm { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Route Create(string name, RouteType routeType, decimal distanceKm)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (distanceKm < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm));

        return new Route
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            RouteType = routeType,
            DistanceKm = distanceKm,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(string name, RouteType routeType, decimal distanceKm)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (distanceKm < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm));

        Name = name.Trim();
        RouteType = routeType;
        DistanceKm = distanceKm;
    }
}
