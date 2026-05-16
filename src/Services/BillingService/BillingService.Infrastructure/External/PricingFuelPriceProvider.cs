using System.Net.Http.Json;
using BillingService.Application.Abstractions;
using BillingService.Domain.ValueObjects;
using Microsoft.Extensions.Options;

namespace BillingService.Infrastructure.External;

public sealed class PricingFuelPriceProvider(HttpClient http, IOptions<PricingServiceOptions> options)
    : IFuelPriceProvider
{
    public async Task<FuelPrice> GetLatestAsync(DateOnly asOf, CancellationToken cancellationToken = default)
    {
        var baseUrl = options.Value.BaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/api/pricing/fuel-prices/latest?asOf={asOf:yyyy-MM-dd}";
        var res = await http.GetAsync(url, cancellationToken);
        res.EnsureSuccessStatusCode();
        var json = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var dto = await res.Content.ReadFromJsonAsync<FuelPriceResponse>(json, cancellationToken)
                  ?? throw new InvalidOperationException("Fuel price response empty.");

        return new FuelPrice(dto.Date, dto.PricePerLiter, dto.FuelType, dto.Source);
    }

    private sealed record FuelPriceResponse(DateOnly Date, decimal PricePerLiter, string FuelType, string Source);
}
