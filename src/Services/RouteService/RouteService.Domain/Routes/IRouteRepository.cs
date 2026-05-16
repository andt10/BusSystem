namespace RouteService.Domain.Routes;

public interface IRouteRepository
{
    Task AddAsync(Route route, CancellationToken cancellationToken = default);
    Task<Route?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Route> Items, int TotalCount)> ListAsync(int page, int pageSize, CancellationToken cancellationToken = default);
}
