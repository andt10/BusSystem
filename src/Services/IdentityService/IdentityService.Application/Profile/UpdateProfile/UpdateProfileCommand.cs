using IdentityService.Application.Auth;
using MediatR;

namespace IdentityService.Application.Profile.UpdateProfile;

public sealed record UpdateProfileCommand(Guid UserId, string? DisplayName, string? PhoneNumber)
    : IRequest<CommandResult>;
