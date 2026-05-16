using System.Security.Claims;
using BookingService.API.Auth;
using BookingService.Application.Bookings.AssignBooking;
using BookingService.Application.Bookings.CancelBooking;
using BookingService.Application.Bookings.CompleteBooking;
using BookingService.Application.Bookings.ConfirmBooking;
using BookingService.Application.Bookings.CreateBooking;
using BookingService.Application.Bookings.GetBooking;
using BookingService.Application.Bookings.ListAdminBookings;
using BookingService.Application.Bookings.ListMyBookings;
using BookingService.Application.Bookings.RateBooking;
using BookingService.Application.UsageHistory;
using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.API.Bookings;

public static class BookingEndpoints
{
    public static WebApplication MapBookingEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/bookings").RequireAuthorization();

        g.MapPost("", async ([FromBody] CreateBookingRequest body, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var id = await sender.Send(
                new CreateBookingCommand(
                    userId,
                    body.RouteId,
                    body.RequestedVehicleType,
                    body.TravelDate,
                    body.PassengerCount,
                    body.Passengers.Select(p => new PassengerInput(p.FullName, p.Phone)).ToList()),
                ct);
            return Results.Created($"/api/bookings/{id}", new { id });
        });

        g.MapGet("", async (ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();
            return Results.Ok(await sender.Send(new ListMyBookingsQuery(userId), ct));
        });

        g.MapGet("usage-history", async (
            ClaimsPrincipal user,
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] BookingStatus? status,
            ISender sender,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();
            return Results.Ok(await sender.Send(new GetUsageHistoryQuery(userId, year, month, status), ct));
        });

        g.MapGet("usage-history/export", async (
            ClaimsPrincipal user,
            [FromQuery] int? year,
            [FromQuery] int? month,
            [FromQuery] BookingStatus? status,
            [FromQuery] string format,
            ISender sender,
            IUsageHistoryExporter exporter,
            CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();

            var normalized = (format ?? "xlsx").Trim().ToLowerInvariant();
            if (normalized is not ("xlsx" or "pdf"))
                return Results.BadRequest(new { title = "format must be xlsx or pdf" });

            var items = await sender.Send(new GetUsageHistoryQuery(userId, year, month, status), ct);
            var stamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            if (normalized == "pdf")
            {
                var bytes = await exporter.ExportPdfAsync(items, ct);
                return Results.File(bytes, "application/pdf", $"usage-history-{stamp}.pdf");
            }

            var excel = await exporter.ExportExcelAsync(items, ct);
            return Results.File(
                excel,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"usage-history-{stamp}.xlsx");
        });

        g.MapGet("{id:guid}", async (Guid id, ClaimsPrincipal user, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();
            var dto = await sender.Send(new GetBookingQuery(id, userId), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPatch("{id:guid}/cancel", async (Guid id, ClaimsPrincipal user, [FromBody] CancelBookingRequest? body, ISender sender, CancellationToken ct) =>
        {
            if (!BookingUserContext.TryGetUserId(user, out var userId))
                return Results.Unauthorized();
            try
            {
                var ok = await sender.Send(new CancelBookingCommand(id, userId, body?.Reason), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = "Cannot cancel", detail = ex.Message });
            }
        });

        g.MapGet("admin", async (
            [FromQuery] BookingStatus? status,
            [FromQuery] DateOnly? fromDate,
            [FromQuery] DateOnly? toDate,
            ISender sender,
            CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListAdminBookingsQuery(status, fromDate, toDate), ct)))
            .RequireAuthorization("AdminOnly");

        g.MapPost("{id:guid}/confirm", async (Guid id, [FromBody] ConfirmBookingRequest body, ISender sender, CancellationToken ct) =>
        {
            try
            {
                var ok = await sender.Send(
                    new ConfirmBookingCommand(id, body.VehicleId, body.DriverId, body.TripId, body.PriceVnd), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = "Cannot confirm", detail = ex.Message });
            }
        }).RequireAuthorization("AdminOnly");

        g.MapPost("{id:guid}/complete", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            try
            {
                var ok = await sender.Send(new CompleteBookingCommand(id), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { title = "Cannot complete", detail = ex.Message });
            }
        }).RequireAuthorization("AdminOnly");

        return app;
    }

    private static Dictionary<string, string[]> ToValidationDictionary(ValidationResult vr) =>
        vr.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}

public sealed record PassengerRequest(string FullName, string? Phone);

public sealed record CreateBookingRequest(
    Guid RouteId,
    Bus.BuildingBlocks.Contracts.Enums.VehicleType RequestedVehicleType,
    DateOnly TravelDate,
    int PassengerCount,
    IReadOnlyList<PassengerRequest> Passengers);

public sealed record CancelBookingRequest(string? Reason);
public sealed record ConfirmBookingRequest(Guid VehicleId, Guid? DriverId, Guid? TripId, decimal PriceVnd);
public sealed record AssignBookingRequest(
    Guid VehicleId,
    Guid DriverId,
    Guid? TripId,
    decimal PriceVnd,
    DateTimeOffset? ActualDepartureAt);
