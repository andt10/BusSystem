using System.Net.Http.Json;
using BookingService.Application.Abstractions;
using Bus.BuildingBlocks.Contracts.Internal;
using Microsoft.Extensions.Options;

namespace BookingService.Infrastructure.External;

public sealed class VehicleAvailabilityClient(HttpClient http, IOptions<VehicleAvailabilityOptions> options)
    : IVehicleAvailabilityClient
{
    public async Task<VehicleAvailabilityDto?> CheckAvailabilityAsync(
        Guid vehicleId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = options.Value.BaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/internal/vehicles/{vehicleId}/availability?date={date:yyyy-MM-dd}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.TryAddWithoutValidation("X-Internal-Key", options.Value.InternalKey);
        var res = await http.SendAsync(req, cancellationToken);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        res.EnsureSuccessStatusCode();
        var json = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return await res.Content.ReadFromJsonAsync<VehicleAvailabilityDto>(json, cancellationToken);
    }
}
