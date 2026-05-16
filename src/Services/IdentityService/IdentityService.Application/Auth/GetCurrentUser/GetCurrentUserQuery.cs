using MediatR;

namespace IdentityService.Application.Auth.GetCurrentUser;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<CurrentUserDto?>;

public sealed record CurrentUserDto(
    Guid Id,
    string Email,
    string? DisplayName,
    string? PhoneNumber,
    IReadOnlyList<string> Roles);
