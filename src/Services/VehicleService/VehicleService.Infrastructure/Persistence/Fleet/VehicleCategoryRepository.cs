using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence.Fleet;

public sealed class VehicleCategoryRepository(VehicleDbContext db) : IVehicleCategoryRepository
{
    public async Task AddAsync(VehicleCategory category, CancellationToken cancellationToken = default) =>
        await db.VehicleCategories.AddAsync(category, cancellationToken);

    public Task<VehicleCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.VehicleCategories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<VehicleCategory?> GetByCodeAsync(string code, CancellationToken cancellationToken = default) =>
        db.VehicleCategories.FirstOrDefaultAsync(x => x.Code == code.Trim().ToUpperInvariant(), cancellationToken);

    public async Task<IReadOnlyList<VehicleCategory>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.VehicleCategories.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await db.VehicleCategories.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
            return false;

        db.VehicleCategories.Remove(entity);
        return true;
    }

    public Task<bool> HasVehiclesAsync(Guid categoryId, CancellationToken cancellationToken = default) =>
        db.FleetVehicles.AnyAsync(x => x.CategoryId == categoryId, cancellationToken);
}
