using System.Security.Claims;
using FluentValidation;
using FluentValidation.Results;
using IdentityService.Application.Auth.GetCurrentUser;
using IdentityService.Application.Auth.LoginUser;
using IdentityService.Application.Auth.RegisterUser;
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

            return Results.Created("/api/identity/me", new
            {
                access_token = result.Token!.AccessToken,
                expires_in = result.Token.ExpiresInSeconds,
                token_type = result.Token.TokenType
            });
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

            return Results.Ok(new
            {
                access_token = result.Token!.AccessToken,
                expires_in = result.Token.ExpiresInSeconds,
                token_type = result.Token.TokenType
            });
        });

        g.MapGet("/me", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            var sub = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
            if (string.IsNullOrEmpty(sub) || !Guid.TryParse(sub, out var userId))
                return Results.Unauthorized();

            var dto = await sender.Send(new GetCurrentUserQuery(userId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).RequireAuthorization();

        return app;
    }

    private static Dictionary<string, string[]> ToValidationDictionary(ValidationResult vr) =>
        vr.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}

public sealed record RegisterUserRequest(string Email, string Password, string? DisplayName, string Role);

public sealed record LoginUserRequest(string Email, string Password);
