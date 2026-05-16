using System.Security.Cryptography;
using System.Text;
using IdentityService.Application.Auth;
using IdentityService.Domain.Tokens;
using IdentityService.Domain.Users;
using IdentityService.Infrastructure.Options;
using IdentityService.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace IdentityService.Infrastructure.Services;

public sealed class RefreshTokenService(
    IdentityDbContext db,
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> options) : IRefreshTokenService
{
    private readonly JwtOptions _opt = options.Value;

    public async Task<(string PlainToken, int ExpiresInSeconds)> IssueAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default)
    {
        var plain = GeneratePlainToken();
        var hash = Hash(plain);
        var expires = DateTime.UtcNow.AddDays(_opt.RefreshTokenDays);
        db.RefreshTokens.Add(RefreshToken.Create(user.Id, hash, expires));
        await db.SaveChangesAsync(cancellationToken);
        var seconds = (int)(expires - DateTime.UtcNow).TotalSeconds;
        return (plain, seconds);
    }

    public async Task<AuthOperationResponse> RotateAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return AuthOperationResponse.Fail("Refresh token is required.");

        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);
        if (stored is null || !stored.IsActive)
            return AuthOperationResponse.Fail("Invalid or expired refresh token.");

        var user = await userManager.FindByIdAsync(stored.UserId.ToString());
        if (user is null)
            return AuthOperationResponse.Fail("User not found.");

        var roles = await userManager.GetRolesAsync(user);
        var access = jwtTokenService.CreateAccessToken(user, roles);
        stored.Revoke();
        var (plain, refreshSeconds) = await IssueAsync(user, cancellationToken);

        return AuthOperationResponse.Ok(access with
        {
            RefreshToken = plain,
            RefreshExpiresInSeconds = refreshSeconds
        });
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var hash = Hash(refreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);
        if (stored is null || !stored.IsActive)
            return;

        stored.Revoke();
        await db.SaveChangesAsync(cancellationToken);
    }

    private static string GeneratePlainToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    private static string Hash(string plain)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plain));
        return Convert.ToHexString(bytes);
    }
}
