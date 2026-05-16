namespace VehicleService.Domain.Fleet;

public sealed class VehicleCategory
{
    private VehicleCategory()
    {
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public int DefaultCapacity { get; private set; }
    public string? Description { get; private set; }

    public static VehicleCategory Create(string code, string name, int defaultCapacity, string? description = null, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code required", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required", nameof(name));
        if (defaultCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(defaultCapacity));

        return new VehicleCategory
        {
            Id = id ?? Guid.NewGuid(),
            Code = code.Trim().ToUpperInvariant(),
            Name = name.Trim(),
            DefaultCapacity = defaultCapacity,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()
        };
    }

    public void Update(string code, string name, int defaultCapacity, string? description)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code required", nameof(code));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required", nameof(name));
        if (defaultCapacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(defaultCapacity));

        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        DefaultCapacity = defaultCapacity;
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
