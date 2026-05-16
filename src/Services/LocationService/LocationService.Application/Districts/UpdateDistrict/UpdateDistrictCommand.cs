using MediatR;

namespace LocationService.Application.Districts.UpdateDistrict;

public sealed record UpdateDistrictCommand(Guid Id, string Name) : IRequest<bool>;
