using IdentityService.Application.Auth;
using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IdentityService.Application.Auth.RegisterUser;

public sealed class RegisterUserCommandHandler(
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService)
    : IRequestHandler<RegisterUserCommand, AuthOperationResponse>
{
    public async Task<AuthOperationResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            return AuthOperationResponse.Fail("Email is already registered.");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName,
            EmailConfirmed = true
        };

        var create = await userManager.CreateAsync(user, request.Password);
        if (!create.Succeeded)
            return AuthOperationResponse.Fail(create.Errors.Select(e => e.Description).ToArray());

        var addRole = await userManager.AddToRoleAsync(user, request.Role);
        if (!addRole.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return AuthOperationResponse.Fail(addRole.Errors.Select(e => e.Description).ToArray());
        }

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
