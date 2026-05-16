using System.Net.Http.Json;
using BookingService.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace BookingService.Infrastructure.External;

public sealed class TripAssignmentClient(HttpClient http, IOptions<VehicleAvailabilityOptions> options)
    : ITripAssignmentClient
{
    public async Task CreateAssignmentAsync(CreateTripAssignmentRequest request, CancellationToken cancellationToken = default)
    {
        var baseUrl = options.Value.BaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/internal/assignments";
        using var req = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(request)
        };
        req.Headers.TryAddWithoutValidation("X-Internal-Key", options.Value.InternalKey);
        var res = await http.SendAsync(req, cancellationToken);
        res.EnsureSuccessStatusCode();
    }
}
