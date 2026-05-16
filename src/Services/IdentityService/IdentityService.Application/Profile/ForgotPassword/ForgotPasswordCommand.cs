using MediatR;

namespace IdentityService.Application.Profile.ForgotPassword;

public sealed record ForgotPasswordCommand(string Email) : IRequest;
