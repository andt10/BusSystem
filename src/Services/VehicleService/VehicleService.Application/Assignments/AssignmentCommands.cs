using FluentValidation;
using MediatR;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;

namespace VehicleService.Application.Assignments;

public sealed record TripAssignmentDto(
    Guid Id,
    Guid BookingId,
    Guid VehicleId,
    Guid DriverId,
    DateOnly TravelDate,
    DateTimeOffset? ActualDepartureAt);

public sealed record CreateTripAssignmentCommand(
    Guid BookingId,
    Guid VehicleId,
    Guid DriverId,
    DateOnly TravelDate,
    DateTimeOffset? ActualDepartureAt) : IRequest<Guid>;

public sealed record ListTripAssignmentsQuery(
    DateOnly FromDate,
    DateOnly ToDate,
    Guid? DriverId) : IRequest<IReadOnlyList<TripAssignmentDto>>;

public sealed class CreateTripAssignmentCommandValidator : AbstractValidator<CreateTripAssignmentCommand>
{
    public CreateTripAssignmentCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.DriverId).NotEmpty();
    }
}

public sealed class AssignmentCommandHandlers(
    ITripAssignmentRepository assignments,
    IVehicleRepository vehicles,
    IDriverRepository drivers,
    IUnitOfWork uow) :
    IRequestHandler<CreateTripAssignmentCommand, Guid>,
    IRequestHandler<ListTripAssignmentsQuery, IReadOnlyList<TripAssignmentDto>>
{
    public async Task<Guid> Handle(CreateTripAssignmentCommand request, CancellationToken cancellationToken)
    {
        if (!await vehicles.ExistsAsync(request.VehicleId, cancellationToken))
            throw new InvalidOperationException("Vehicle not found.");
        if (await drivers.GetByIdAsync(request.DriverId, cancellationToken) is null)
            throw new InvalidOperationException("Driver not found.");
        if (await assignments.IsDriverAssignedAsync(request.DriverId, request.TravelDate, cancellationToken))
            throw new InvalidOperationException("Driver is already assigned on this date.");

        var assignment = TripAssignment.Create(
            request.BookingId,
            request.VehicleId,
            request.DriverId,
            request.TravelDate,
            request.ActualDepartureAt);

        await assignments.AddAsync(assignment, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return assignment.Id;
    }

    public async Task<IReadOnlyList<TripAssignmentDto>> Handle(ListTripAssignmentsQuery request, CancellationToken cancellationToken)
    {
        var items = await assignments.ListByDateRangeAsync(request.FromDate, request.ToDate, request.DriverId, cancellationToken);
        return items.Select(a => new TripAssignmentDto(
            a.Id, a.BookingId, a.VehicleId, a.DriverId, a.TravelDate, a.ActualDepartureAt)).ToList();
    }
}
