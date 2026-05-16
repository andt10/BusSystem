using IdentityService.Application.Users;
using IdentityService.Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Identity;

public static class UsersEndpoints
{
    public static WebApplication MapUsersEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/identity/users").RequireAuthorization(p => p.RequireRole(RoleNames.Admin));

        g.MapGet("", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListUsersQuery(), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetUserQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] UpdateUserRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new UpdateUserCommand(id, body.DisplayName, body.Role), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(new DeleteUserCommand(id), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}

public sealed record UpdateUserRequest(string? DisplayName, string Role);
