using Bus.BuildingBlocks.Contracts.Enums;
using MediatR;

namespace BookingService.Application.Bookings.CreateBooking;

public sealed record PassengerInput(string FullName, string? Phone);

public sealed record CreateBookingCommand(
    Guid UserId,
    Guid RouteId,
    VehicleType RequestedVehicleType,
    DateOnly TravelDate,
    int PassengerCount,
    IReadOnlyList<PassengerInput> Passengers) : IRequest<Guid>;
