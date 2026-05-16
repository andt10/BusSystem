namespace BookingService.Domain.Bookings;

public sealed class BookingPassenger
{
    private BookingPassenger()
    {
    }

    public Guid Id { get; private set; }
    public Guid BookingId { get; private set; }
    public string FullName { get; private set; } = null!;
    public string? Phone { get; private set; }

    public static BookingPassenger Create(Guid bookingId, string fullName, string? phone)
    {
        if (bookingId == Guid.Empty)
            throw new ArgumentException("BookingId required", nameof(bookingId));
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("FullName required", nameof(fullName));

        return new BookingPassenger
        {
            Id = Guid.NewGuid(),
            BookingId = bookingId,
            FullName = fullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()
        };
    }
}
