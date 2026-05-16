namespace LocationService.Domain.Locations;

public sealed class PickupPoint
{
    private PickupPoint()
    {
    }

    public Guid Id { get; private set; }
    public Guid DistrictId { get; private set; }
    public string Name { get; private set; } = null!;

    public static PickupPoint Create(Guid districtId, string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            DistrictId = districtId,
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name required") : name.Trim()
        };

    public void Update(Guid districtId, string name)
    {
        DistrictId = districtId;
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name required") : name.Trim();
    }
}
