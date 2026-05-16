namespace VehicleService.Application.Categories;

public sealed record VehicleCategoryDto(
    Guid Id,
    string Code,
    string Name,
    int DefaultCapacity,
    string? Description);

public static class VehicleCategoryMapping
{
    public static VehicleCategoryDto ToDto(Domain.Fleet.VehicleCategory c) =>
        new(c.Id, c.Code, c.Name, c.DefaultCapacity, c.Description);
}
