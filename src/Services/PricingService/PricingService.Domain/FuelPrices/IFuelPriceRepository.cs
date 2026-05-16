namespace PricingService.Domain.FuelPrices;

public interface IFuelPriceRepository
{
    Task<FuelPrice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FuelPrice?> GetLatestOnOrBeforeAsync(DateOnly asOf, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FuelPrice>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(FuelPrice entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(FuelPrice entity, CancellationToken cancellationToken = default);
}
