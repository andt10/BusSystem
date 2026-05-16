using System.Security.Claims;
using BookingService.API.Auth;
using BookingService.Application.VehicleRequests;
using BookingService.Domain.VehicleRequests;
using Bus.BuildingBlocks.Contracts.Enums;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.API.VehicleRequests;

public static class VehicleRequestEndpoints
{
    public static WebApplication MapVehicleRequestEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/bookings/requests").RequireAuthorization();

        g.MapGet("", async (
            ClaimsPrincipal user,
            [FromQuery] VehicleRequestStatus? status,
            [FromQuery] int page,
            [FromQuery] int pageSize,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var result = await sender.Send(
                new ListVehicleRequestsQuery(userId, BookingUserContext.IsAdmin(user), status, page, pageSize),
                ct);
            return Results.Ok(result);
        });

        g.MapGet("{id:guid}", async (Guid id, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var dto = await sender.Send(
                new GetVehicleRequestQuery(id, userId, BookingUserContext.IsAdmin(user)), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async (
            [FromBody] CreateVehicleRequestBody body,
            ClaimsPrincipal user,
            IValidator<CreateVehicleRequestCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var cmd = new CreateVehicleRequestCommand(userId, body.VehicleType, body.Quantity, body.DateNeeded, body.Purpose);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            var id = await sender.Send(cmd, ct);
            return Results.Created($"/api/bookings/requests/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (
            Guid id,
            [FromBody] UpdateVehicleRequestBody body,
            ClaimsPrincipal user,
            IValidator<UpdateVehicleRequestCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var cmd = new UpdateVehicleRequestCommand(
                id, userId, BookingUserContext.IsAdmin(user), body.VehicleType, body.Quantity, body.DateNeeded, body.Purpose);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            try
            {
                var updated = await sender.Send(cmd, ct);
                return updated ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
        });

        g.MapDelete("{id:guid}", async (Guid id, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            try
            {
                var deleted = await sender.Send(
                    new DeleteVehicleRequestCommand(id, userId, BookingUserContext.IsAdmin(user)), ct);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
        });

        g.MapPost("{id:guid}/approve", async (Guid id, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.IsAdmin(user))
                return Results.Forbid();
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            try
            {
                var ok = await sender.Send(new ApproveVehicleRequestCommand(id, userId), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
        });

        g.MapPost("{id:guid}/reject", async (
            Guid id,
            [FromBody] RejectVehicleRequestBody? body,
            ClaimsPrincipal user,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.IsAdmin(user))
                return Results.Forbid();
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            try
            {
                var ok = await sender.Send(new RejectVehicleRequestCommand(id, userId, body?.Reason), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
        });

        g.MapPost("{id:guid}/assign-vehicle", async (
            Guid id,
            [FromBody] AssignVehicleBody body,
            ClaimsPrincipal user,
            IValidator<AssignVehicleRequestCommand> validator,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.IsAdmin(user))
                return Results.Forbid();

            var cmd = new AssignVehicleRequestCommand(id, body.VehicleId);
            var vr = await validator.ValidateAsync(cmd, ct);
            if (!vr.IsValid)
                return Results.ValidationProblem(ToValidationDictionary(vr));

            try
            {
                var ok = await sender.Send(cmd, ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
        });

        g.MapPost("{id:guid}/complete", async (Guid id, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.IsAdmin(user))
                return Results.Forbid();

            try
            {
                var ok = await sender.Send(new CompleteVehicleRequestCommand(id), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = ex.Message });
            }
        });

        return app;
    }

    private static Dictionary<string, string[]> ToValidationDictionary(ValidationResult vr) =>
        vr.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}

public sealed record CreateVehicleRequestBody(
    VehicleType VehicleType,
    int Quantity,
    DateOnly DateNeeded,
    string Purpose);

public sealed record UpdateVehicleRequestBody(
    VehicleType VehicleType,
    int Quantity,
    DateOnly DateNeeded,
    string Purpose);

public sealed record RejectVehicleRequestBody(string? Reason);

public sealed record AssignVehicleBody(Guid VehicleId);
