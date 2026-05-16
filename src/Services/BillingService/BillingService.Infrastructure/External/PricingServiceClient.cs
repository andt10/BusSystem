using System.Net.Http.Json;
using BillingService.Application.Abstractions;
using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Internal;
using Microsoft.Extensions.Options;

namespace BillingService.Infrastructure.External;

public sealed class PricingServiceOptions
{
    public string BaseUrl { get; set; } = "http://localhost:5110";
    public string InternalKey { get; set; } = "";
}

public sealed class PricingServiceClient(HttpClient http, IOptions<PricingServiceOptions> options) : IPricingClient
{
    public async Task<SupplierPricingSnapshotDto?> GetSupplierPricingSnapshotAsync(
        Guid supplierId,
        VehicleType vehicleType,
        DateOnly asOf,
        CancellationToken cancellationToken = default)
    {
        var baseUrl = options.Value.BaseUrl.TrimEnd('/');
        var url =
            $"{baseUrl}/internal/suppliers/{supplierId}/pricing-snapshot?vehicleType={vehicleType}&asOf={asOf:yyyy-MM-dd}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.TryAddWithoutValidation("X-Internal-Key", options.Value.InternalKey);
        var res = await http.SendAsync(req, cancellationToken);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        res.EnsureSuccessStatusCode();
        var json = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return await res.Content.ReadFromJsonAsync<SupplierPricingSnapshotDto>(json, cancellationToken);
    }
}
