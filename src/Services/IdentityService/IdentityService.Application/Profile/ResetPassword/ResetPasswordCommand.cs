using IdentityService.Application.Auth;
using MediatR;

namespace IdentityService.Application.Profile.ResetPassword;

public sealed record ResetPasswordCommand(string Email, string Token, string NewPassword)
    : IRequest<CommandResult>;
