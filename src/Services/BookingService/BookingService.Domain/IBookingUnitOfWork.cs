namespace BookingService.Domain;

public interface IBookingUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
