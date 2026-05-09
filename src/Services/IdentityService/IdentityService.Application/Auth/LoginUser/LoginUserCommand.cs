using MediatR;

namespace IdentityService.Application.Auth.LoginUser;

public sealed record LoginUserCommand(string Email, string Password)
    : IRequest<AuthOperationResponse>;
