using MediatR;

namespace IdentityService.Application.Auth.RegisterUser;

public sealed record RegisterUserCommand(string Email, string Password, string? DisplayName, string Role)
    : IRequest<AuthOperationResponse>;
