using BillingService.Application.Abstractions;
using BillingService.Domain.ValueObjects;

namespace BillingService.Infrastructure.External;

public sealed class StubFuelPriceProvider : IFuelPriceProvider
{
    public Task<FuelPrice> GetLatestAsync(DateOnly asOf, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new FuelPrice(asOf, 21000m, "RON95", "PetrolimexStub"));
    }
}
