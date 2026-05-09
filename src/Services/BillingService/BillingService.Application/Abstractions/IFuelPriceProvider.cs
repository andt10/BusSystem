using BillingService.Domain.ValueObjects;

namespace BillingService.Application.Abstractions;

public interface IFuelPriceProvider
{
    Task<FuelPrice> GetLatestAsync(DateOnly asOf, CancellationToken cancellationToken = default);
}
