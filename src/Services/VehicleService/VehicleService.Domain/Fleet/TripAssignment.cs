namespace VehicleService.Domain.Fleet;

public sealed class TripAssignment
{
    private TripAssignment()
    {
    }

    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public Guid VehicleId { get; private set; }
    public Guid DriverId { get; private set; }
    public DateOnly TravelDate { get; private set; }
    public DateTimeOffset? ActualDepartureAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static TripAssignment Create(
        Guid bookingId,
        Guid vehicleId,
        Guid driverId,
        DateOnly travelDate,
        DateTimeOffset? actualDepartureAt)
    {
        if (bookingId == Guid.Empty)
            throw new ArgumentException("Booking required", nameof(bookingId));
        if (vehicleId == Guid.Empty)
            throw new ArgumentException("Vehicle required", nameof(vehicleId));
        if (driverId == Guid.Empty)
            throw new ArgumentException("Driver required", nameof(driverId));

        return new TripAssignment
        {
            Id = Guid.NewGuid(),
            BookingId = bookingId,
            VehicleId = vehicleId,
            DriverId = driverId,
            TravelDate = travelDate,
            ActualDepartureAt = actualDepartureAt,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}
