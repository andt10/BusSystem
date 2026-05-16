using BookingService.Domain.VehicleRequests;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Persistence;

public sealed class VehicleRequestRepository(BookingDbContext db) : IVehicleRequestRepository
{
    public async Task AddAsync(VehicleRequest request, CancellationToken cancellationToken = default) =>
        await db.VehicleRequests.AddAsync(request, cancellationToken);

    public Task<VehicleRequest?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.VehicleRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await db.VehicleRequests.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (entity is null)
            return false;
        db.VehicleRequests.Remove(entity);
        return true;
    }

    public async Task<(IReadOnlyList<VehicleRequest> Items, int TotalCount)> ListAsync(
        Guid? requestedByUserId,
        VehicleRequestStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = db.VehicleRequests.AsNoTracking().AsQueryable();
        if (requestedByUserId.HasValue)
            query = query.Where(r => r.RequestedByUserId == requestedByUserId.Value);
        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        query = query.OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }
}
