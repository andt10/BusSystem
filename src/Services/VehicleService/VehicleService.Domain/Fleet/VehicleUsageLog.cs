namespace VehicleService.Domain.Fleet;

public sealed class VehicleUsageLog
{
    private VehicleUsageLog()
    {
    }

    public Guid Id { get; private set; }
    public Guid VehicleId { get; private set; }
    public Guid BookingId { get; private set; }
    public DateOnly UsageDate { get; private set; }
    public decimal DistanceKm { get; private set; }
    public Guid? DriverId { get; private set; }
    public string? Notes { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static VehicleUsageLog Create(
        Guid vehicleId,
        Guid bookingId,
        DateOnly usageDate,
        decimal distanceKm,
        Guid? driverId,
        string? notes)
    {
        if (vehicleId == Guid.Empty)
            throw new ArgumentException("Vehicle required", nameof(vehicleId));
        if (bookingId == Guid.Empty)
            throw new ArgumentException("Booking required", nameof(bookingId));
        if (distanceKm < 0)
            throw new ArgumentOutOfRangeException(nameof(distanceKm));

        return new VehicleUsageLog
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicleId,
            BookingId = bookingId,
            UsageDate = usageDate,
            DistanceKm = distanceKm,
            DriverId = driverId,
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
