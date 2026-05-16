namespace VehicleService.Domain.Fleet;

public sealed class Driver
{
    private Driver()
    {
    }

    public Guid Id { get; private set; }
    public string FullName { get; private set; } = null!;
    public string LicenseNumber { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public DriverStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Driver Create(string fullName, string licenseNumber, string phone, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name required", nameof(fullName));
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("License number required", nameof(licenseNumber));
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone required", nameof(phone));

        return new Driver
        {
            Id = id ?? Guid.NewGuid(),
            FullName = fullName.Trim(),
            LicenseNumber = licenseNumber.Trim().ToUpperInvariant(),
            Phone = phone.Trim(),
            Status = DriverStatus.Active,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(string fullName, string licenseNumber, string phone, DriverStatus status)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name required", nameof(fullName));
        if (string.IsNullOrWhiteSpace(licenseNumber))
            throw new ArgumentException("License number required", nameof(licenseNumber));
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone required", nameof(phone));

        FullName = fullName.Trim();
        LicenseNumber = licenseNumber.Trim().ToUpperInvariant();
        Phone = phone.Trim();
        Status = status;
    }
}
