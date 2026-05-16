using Bus.BuildingBlocks.Contracts.Enums;

namespace BookingService.Domain.Bookings;

public sealed class BookingRequest
{
    private BookingRequest()
    {
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid RouteId { get; private set; }
    public VehicleType RequestedVehicleType { get; private set; }
    public DateOnly TravelDate { get; private set; }
    public int PassengerCount { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static BookingRequest Create(
        Guid userId,
        Guid routeId,
        VehicleType requestedVehicleType,
        DateOnly travelDate,
        int passengerCount)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId required", nameof(userId));
        if (routeId == Guid.Empty)
            throw new ArgumentException("RouteId required", nameof(routeId));
        if (passengerCount < 1)
            throw new ArgumentOutOfRangeException(nameof(passengerCount));

        return new BookingRequest
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RouteId = routeId,
            RequestedVehicleType = requestedVehicleType,
            TravelDate = travelDate,
            PassengerCount = passengerCount,
            Status = BookingStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void MarkConfirmed() => Status = BookingStatus.Confirmed;

    public void MarkCancelled() => Status = BookingStatus.Cancelled;
}
