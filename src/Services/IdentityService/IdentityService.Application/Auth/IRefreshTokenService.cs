using IdentityService.Domain.Users;

namespace IdentityService.Application.Auth;

public interface IRefreshTokenService
{
    Task<(string PlainToken, int ExpiresInSeconds)> IssueAsync(ApplicationUser user, CancellationToken cancellationToken = default);

    Task<AuthOperationResponse> RotateAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default);
}
