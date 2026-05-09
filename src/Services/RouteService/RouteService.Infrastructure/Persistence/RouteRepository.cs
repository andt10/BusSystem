using Microsoft.EntityFrameworkCore;
using RouteService.Domain.Routes;

namespace RouteService.Infrastructure.Persistence;

public sealed class RouteRepository(RouteDbContext db) : IRouteRepository
{
    public async Task AddAsync(Route route, CancellationToken cancellationToken = default)
    {
        await db.Routes.AddAsync(route, cancellationToken);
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
