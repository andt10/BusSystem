using Bus.BuildingBlocks.Contracts.Internal;
using MediatR;

namespace VehicleService.Application.Internal;

public sealed record CheckVehicleAvailabilityQuery(Guid VehicleId, DateOnly Date) : IRequest<VehicleAvailabilityDto>;

public sealed class CheckVehicleAvailabilityQueryHandler : IRequestHandler<CheckVehicleAvailabilityQuery, VehicleAvailabilityDto>
{
    public Task<VehicleAvailabilityDto> Handle(CheckVehicleAvailabilityQuery request, CancellationToken cancellationToken)
    {
        if (request.VehicleId == Guid.Empty)
            return Task.FromResult(new VehicleAvailabilityDto(request.VehicleId, request.Date, false, "Invalid vehicle id."));

        // Placeholder until fleet entities exist (Phase 1): any non-empty vehicle id is schedulable.
        return Task.FromResult(new VehicleAvailabilityDto(request.VehicleId, request.Date, true, null));
    }
}
