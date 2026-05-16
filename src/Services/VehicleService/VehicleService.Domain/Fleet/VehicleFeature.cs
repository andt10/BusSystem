namespace VehicleService.Domain.Fleet;

public sealed class VehicleFeature
{
    private VehicleFeature()
    {
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    public static VehicleFeature Create(string code, string name, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code required", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required", nameof(name));

        return new VehicleFeature
        {
            Id = id ?? Guid.NewGuid(),
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim()
        };
    }
}
