using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;

namespace BookingService.Domain;

public interface IBookingRepository
{
    Task AddRequestAsync(BookingRequest request, CancellationToken cancellationToken = default);
    Task AddBookingAsync(Booking booking, CancellationToken cancellationToken = default);
    Task<Booking?> GetBookingAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookingRequest?> GetRequestAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> ListAdminAsync(
        BookingStatus? status,
        DateOnly? fromDate,
        DateOnly? toDate,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Booking>> ListUsageHistoryAsync(
        Guid userId,
        int? year,
        int? month,
        BookingStatus? status,
        CancellationToken cancellationToken = default);
    Task<bool> IsVehicleBookedAsync(Guid vehicleId, DateOnly date, Guid? excludeBookingId, CancellationToken cancellationToken = default);
}
