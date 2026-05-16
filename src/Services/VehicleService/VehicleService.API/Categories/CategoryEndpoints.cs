using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleService.Application.Categories;

namespace VehicleService.API.Categories;

public static class CategoryEndpoints
{
    public static WebApplication MapCategoryEndpoints(this WebApplication app)
    {
        var g = app.MapGroup("/api/vehicles/categories");

        g.MapGet("", async (ISender sender, CancellationToken ct) =>
            Results.Ok(await sender.Send(new ListVehicleCategoriesQuery(), ct)));

        g.MapGet("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetVehicleCategoryQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        });

        g.MapPost("", async ([FromBody] UpsertCategoryRequest body, ISender sender, CancellationToken ct) =>
        {
            var id = await sender.Send(
                new CreateVehicleCategoryCommand(body.Code, body.Name, body.DefaultCapacity, body.Description), ct);
            return Results.Created($"/api/vehicles/categories/{id}", new { id });
        });

        g.MapPut("{id:guid}", async (Guid id, [FromBody] UpsertCategoryRequest body, ISender sender, CancellationToken ct) =>
        {
            var ok = await sender.Send(
                new UpdateVehicleCategoryCommand(id, body.Code, body.Name, body.DefaultCapacity, body.Description), ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        g.MapDelete("{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            try
            {
                var ok = await sender.Send(new DeleteVehicleCategoryCommand(id), ct);
                return ok ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { error = ex.Message });
            }
        });

        return app;
    }
}

public sealed record UpsertCategoryRequest(string Code, string Name, int DefaultCapacity, string? Description);
