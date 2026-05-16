using System.Security.Claims;
using FluentValidation;
using FluentValidation.Results;
using IdentityService.Application.Auth;
using IdentityService.Application.Auth.GetCurrentUser;
using IdentityService.Application.Auth.LoginUser;
using IdentityService.Application.Auth.RegisterUser;
using IdentityService.Application.Profile.ChangePassword;
using IdentityService.Application.Profile.ForgotPassword;
using IdentityService.Application.Profile.ResetPassword;
using IdentityService.Application.Profile.UpdateProfile;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Identity;

public static class IdentityEndpoints
{
    public static WebApplication MapIdentityEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/identity");

        g.MapPost("/register", async (
            [FromBody] RegisterUserRequest body,
            IValidator<RegisterUserCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            var cmd = new RegisterUserCommand(body.Email, body.Password, body.DisplayName, body.Role);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            var result = await sender.Send(cmd, ct);
            if (!result.Succeeded)
                return Results.BadRequest(new { errors = result.Errors });

            return Results.Created("/api/identity/profile", ToTokenResponse(result.Token!));
        });

        g.MapPost("/login", async (
            [FromBody] LoginUserRequest body,
            IValidator<LoginUserCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            var cmd = new LoginUserCommand(body.Email, body.Password);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            var result = await sender.Send(cmd, ct);
            if (!result.Succeeded)
                return Results.Unauthorized();

            return Results.Ok(ToTokenResponse(result.Token!));
        });

        g.MapPost("/refresh", async (
            [FromBody] RefreshTokenRequest body,
            IRefreshTokenService refreshTokens,
            CancellationToken ct) =>
        {
            var result = await refreshTokens.RotateAsync(body.RefreshToken, ct);
            return result.Succeeded
                ? Results.Ok(ToTokenResponse(result.Token!))
                : Results.Unauthorized();
        });

        g.MapPost("/logout", async (
            [FromBody] RefreshTokenRequest body,
            IRefreshTokenService refreshTokens,
            CancellationToken ct) =>
        {
            await refreshTokens.RevokeAsync(body.RefreshToken, ct);
            return Results.NoContent();
        });

        g.MapGet("/me", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var dto = await sender.Send(new GetCurrentUserQuery(userId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).RequireAuthorization();

        var profile = g.MapGroup("/profile").RequireAuthorization();

        profile.MapGet("", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var dto = await sender.Send(new GetCurrentUserQuery(userId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        profile.MapPut("", async (
            ClaimsPrincipal user,
            [FromBody] UpdateProfileRequest body,
            IValidator<UpdateProfileCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var cmd = new UpdateProfileCommand(userId, body.DisplayName, body.PhoneNumber);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            var result = await sender.Send(cmd, ct);
            if (!result.Succeeded)
                return Results.BadRequest(new { errors = result.Errors });

            var dto = await sender.Send(new GetCurrentUserQuery(userId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("/change-password", async (
            ClaimsPrincipal user,
            [FromBody] ChangePasswordRequest body,
            IValidator<ChangePasswordCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var cmd = new ChangePasswordCommand(userId, body.CurrentPassword, body.NewPassword);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            var result = await sender.Send(cmd, ct);
            return result.Succeeded ? Results.NoContent() : Results.BadRequest(new { errors = result.Errors });
        }).RequireAuthorization();

        g.MapPost("/forgot-password", async (
            [FromBody] ForgotPasswordRequest body,
            IValidator<ForgotPasswordCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            var cmd = new ForgotPasswordCommand(body.Email);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            await sender.Send(cmd, ct);
            return Results.Accepted();
        });

        g.MapPost("/reset-password", async (
            [FromBody] ResetPasswordRequest body,
            IValidator<ResetPasswordCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            var cmd = new ResetPasswordCommand(body.Email, body.Token, body.NewPassword);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            var result = await sender.Send(cmd, ct);
            return result.Succeeded ? Results.NoContent() : Results.BadRequest(new { errors = result.Errors });
        });

        return app;
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out Guid userId)
    {
        userId = default;
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        return !string.IsNullOrEmpty(sub) && Guid.TryParse(sub, out userId);
    }

    private static object ToTokenResponse(AuthTokenResult token) => new
    {
        access_token = token.AccessToken,
        expires_in = token.ExpiresInSeconds,
        token_type = token.TokenType,
        refresh_token = token.RefreshToken,
        refresh_expires_in = token.RefreshExpiresInSeconds
    };

    private static Dictionary<string, string[]> ToValidationDictionary(ValidationResult vr) =>
        vr.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}

public sealed record RegisterUserRequest(string Email, string Password, string? DisplayName, string Role);

public sealed record LoginUserRequest(string Email, string Password);

public sealed record RefreshTokenRequest(string RefreshToken);

public sealed record UpdateProfileRequest(string? DisplayName, string? PhoneNumber);

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);
