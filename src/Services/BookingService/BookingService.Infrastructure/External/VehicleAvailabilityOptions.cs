namespace BookingService.Infrastructure.External;

public sealed class VehicleAvailabilityOptions
{
    public string BaseUrl { get; set; } = "http://localhost:5103";
    public string InternalKey { get; set; } = "";
}
