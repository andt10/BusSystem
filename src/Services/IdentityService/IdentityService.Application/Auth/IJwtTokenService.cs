using IdentityService.Domain.Users;

namespace IdentityService.Application.Auth;

public interface IJwtTokenService
{
    AuthTokenResult CreateAccessToken(ApplicationUser user, IList<string> roles);
}
