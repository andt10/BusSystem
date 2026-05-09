namespace LocationService.Domain;

public interface ILocationUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
