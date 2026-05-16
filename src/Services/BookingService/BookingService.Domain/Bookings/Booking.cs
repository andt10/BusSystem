using Bus.BuildingBlocks.Contracts.Enums;

namespace BookingService.Domain.Bookings;

public sealed class Booking
{
    private readonly List<BookingPassenger> _passengers = [];

    private Booking()
    {
    }

    public Guid Id { get; private set; }
    public Guid BookingRequestId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid RouteId { get; private set; }
    public string RouteName { get; private set; } = "";
    public string RouteType { get; private set; } = "Daily";
    public VehicleType RequestedVehicleType { get; private set; }
    public string? AssignedVehiclePlate { get; private set; }
    public string? DriverName { get; private set; }
    public DateOnly TravelDate { get; private set; }
    public int PassengerCount { get; private set; }
    public BookingStatus Status { get; private set; }
    public Guid? VehicleId { get; private set; }
    public Guid? DriverId { get; private set; }
    public Guid? TripId { get; private set; }
    public decimal? PriceVnd { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }
    public int? RatingStars { get; private set; }
    public string? RatingComment { get; private set; }

    public IReadOnlyCollection<BookingPassenger> Passengers => _passengers;

    public static (Booking Booking, BookingRequest Request) Create(
        Guid userId,
        Guid routeId,
        string routeName,
        string routeType,
        VehicleType vehicleType,
        DateOnly travelDate,
        int passengerCount,
        IEnumerable<(string FullName, string? Phone)>? passengers = null)
    {
        var request = BookingRequest.Create(userId, routeId, vehicleType, travelDate, passengerCount);
        var booking = CreateFromRequest(request, passengers ?? []);
        booking.SetRouteInfo(routeName, routeType);
        return (booking, request);
    }

    public void SetRouteInfo(string routeName, string routeType)
    {
        RouteName = string.IsNullOrWhiteSpace(routeName) ? $"Tuyến {RouteId:N}" : routeName.Trim();
        RouteType = string.IsNullOrWhiteSpace(routeType) ? "Daily" : routeType.Trim();
    }

    public static Booking CreateFromRequest(
        BookingRequest request,
        IEnumerable<(string FullName, string? Phone)> passengers)
    {
        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            BookingRequestId = request.Id,
            UserId = request.UserId,
            RouteId = request.RouteId,
            RouteName = $"Tuyến {request.RouteId:N}",
            RouteType = "Daily",
            RequestedVehicleType = request.RequestedVehicleType,
            TravelDate = request.TravelDate,
            PassengerCount = request.PassengerCount,
            Status = BookingStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };

        foreach (var (fullName, phone) in passengers)
            booking._passengers.Add(BookingPassenger.Create(booking.Id, fullName, phone));

        return booking;
    }

    public void Confirm(Guid vehicleId, Guid? driverId, Guid? tripId, decimal priceVnd)
    {
        if (Status != BookingStatus.Pending)
            throw new InvalidOperationException("Only pending bookings can be confirmed.");

        VehicleId = vehicleId;
        DriverId = driverId;
        TripId = tripId;
        PriceVnd = priceVnd;
        AssignedVehiclePlate ??= vehicleId.ToString();
        Status = BookingStatus.Confirmed;
        ConfirmedAt = DateTimeOffset.UtcNow;
    }

    public void Confirm(Guid? vehicleId, Guid? driverId, string? vehiclePlate = null, string? driverName = null, decimal? priceVnd = null)
    {
        if (!vehicleId.HasValue || vehicleId == Guid.Empty)
            throw new ArgumentException("Vehicle is required.", nameof(vehicleId));

        Confirm(vehicleId.Value, driverId, null, priceVnd ?? 0);
        if (!string.IsNullOrWhiteSpace(vehiclePlate))
            AssignedVehiclePlate = vehiclePlate.Trim();
        if (!string.IsNullOrWhiteSpace(driverName))
            DriverName = driverName.Trim();
    }

    public void StartTrip()
    {
        if (Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed bookings can start.");
        Status = BookingStatus.InProgress;
    }

    public void Cancel() => Cancel(null);

    public void Assign(Guid vehicleId, Guid driverId, Guid? tripId, decimal priceVnd, DateTimeOffset? actualDepartureAt)
    {
        if (Status is BookingStatus.Completed or BookingStatus.Cancelled)
            throw new InvalidOperationException("Cannot assign a completed or cancelled booking.");

        VehicleId = vehicleId;
        DriverId = driverId;
        TripId = tripId;
        PriceVnd = priceVnd;
        Status = BookingStatus.Confirmed;
        ConfirmedAt = actualDepartureAt ?? ConfirmedAt ?? DateTimeOffset.UtcNow;
    }

    public void Complete()
    {
        if (Status is not (BookingStatus.Confirmed or BookingStatus.InProgress))
            throw new InvalidOperationException("Only confirmed bookings can be completed.");

        Status = BookingStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel(string? reason)
    {
        if (Status is BookingStatus.Completed or BookingStatus.Cancelled)
            throw new InvalidOperationException("Cannot cancel this booking.");

        Status = BookingStatus.Cancelled;
        CancelledAt = DateTimeOffset.UtcNow;
        CancellationReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }

    public bool BelongsTo(Guid userId) => UserId == userId;

    public void Rate(int stars, string? comment)
    {
        if (Status != BookingStatus.Completed)
            throw new InvalidOperationException("Only completed bookings can be rated.");
        if (RatingStars.HasValue)
            throw new InvalidOperationException("Booking has already been rated.");
        if (stars is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(stars));

        RatingStars = stars;
        RatingComment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
    }
}
