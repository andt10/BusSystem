using IdentityService.Application.Auth;
using MediatR;

namespace IdentityService.Application.Profile.ChangePassword;

public sealed record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword)
    : IRequest<CommandResult>;
