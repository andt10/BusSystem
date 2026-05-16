using IdentityService.Application.Auth;
using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Auth.LoginUser;

public sealed class LoginUserCommandHandler(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService)
    : IRequestHandler<LoginUserCommand, AuthOperationResponse>
{
    public async Task<AuthOperationResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return AuthOperationResponse.Fail("Invalid email or password.");

        var signIn = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (signIn.IsLockedOut)
            return AuthOperationResponse.Fail("Account is locked. Try again later.");
        if (!signIn.Succeeded)
            return AuthOperationResponse.Fail("Invalid email or password.");

        var roles = await userManager.GetRolesAsync(user);
        var access = jwtTokenService.CreateAccessToken(user, roles);
        var (refresh, refreshSeconds) = await refreshTokenService.IssueAsync(user, cancellationToken);
        return AuthOperationResponse.Ok(access with
        {
            RefreshToken = refresh,
            RefreshExpiresInSeconds = refreshSeconds
        });
    }
}
