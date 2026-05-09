using MediatR;

namespace LocationService.Application.Districts.CreateDistrict;

public sealed record CreateDistrictCommand(string Name) : IRequest<Guid>;
