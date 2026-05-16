using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence.Fleet;

public sealed class VehicleFeatureRepository(VehicleDbContext db) : IVehicleFeatureRepository
{
    public async Task<IReadOnlyList<VehicleFeature>> ListAsync(CancellationToken cancellationToken = default) =>
        await db.VehicleFeatures.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);

    public async Task<bool> AllExistAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0)
            return true;

        var count = await db.VehicleFeatures.CountAsync(x => idList.Contains(x.Id), cancellationToken);
        return count == idList.Count;
    }
}
