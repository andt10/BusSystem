namespace BookingService.Application.Abstractions;

public sealed record CreateTripAssignmentRequest(
    Guid BookingId,
    Guid VehicleId,
    Guid DriverId,
    DateOnly TravelDate,
    DateTimeOffset? ActualDepartureAt);

public interface ITripAssignmentClient
{
    Task CreateAssignmentAsync(CreateTripAssignmentRequest request, CancellationToken cancellationToken = default);
}
