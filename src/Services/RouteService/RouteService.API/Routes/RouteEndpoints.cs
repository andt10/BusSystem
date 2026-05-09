using MediatR;
using Microsoft.AspNetCore.Mvc;
using RouteService.Application.Routes.CreateRoute;
using RouteService.Application.Routes.GetRoutes;
using RouteService.Domain.Routes;

namespace RouteService.API.Routes;

public static class RouteEndpoints
{
    public static WebApplication MapRouteEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/routes");

        g.MapPost("", async ([FromBody] CreateRouteRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateRouteCommand(body.Name, body.RouteType, body.DistanceKm), ct);
            return Results.Created($"/api/routes/{id}", new { id });
        });

        g.MapGet("", async ([FromQuery] int page, [FromQuery] int pageSize, ISender sender, CancellationToken ct) =>
        {
            page = page <= 0 ? 1 : page;
            pageSize = pageSize <= 0 ? 20 : pageSize;
            var result = await sender.Send(new GetRoutesQuery(page, pageSize), ct);
            return Results.Ok(result);
        });

        return app;
    }
}

public sealed record CreateRouteRequest(string Name, RouteType RouteType, decimal DistanceKm);
