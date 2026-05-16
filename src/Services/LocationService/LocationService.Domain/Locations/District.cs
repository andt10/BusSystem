namespace LocationService.Domain.Locations;

public sealed class District
{
    private District()
    {
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;

    public static District Create(string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name required") : name.Trim()
        };

    public void Rename(string name) =>
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name required") : name.Trim();
}
