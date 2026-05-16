using Microsoft.EntityFrameworkCore;
using RouteService.Domain.Routes;

namespace RouteService.Infrastructure.Persistence;

public sealed class RouteRepository(RouteDbContext db) : IRouteRepository
{
    public async Task AddAsync(Route route, CancellationToken cancellationToken = default)
    {
        await db.Routes.AddAsync(route, cancellationToken);
    }

    public Task<Route?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Routes.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var route = await db.Routes.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (route is null)
            return false;

        db.Routes.Remove(route);
        return true;
    }

    public async Task<(IReadOnlyList<Route> Items, int TotalCount)> ListAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = db.Routes.AsNoTracking().OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}
