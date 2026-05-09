namespace BillingService.Domain.ValueObjects;

public readonly record struct Money(decimal Amount, string Currency = "VND")
{
    public Money Round() => new(decimal.Round(Amount, 0, MidpointRounding.AwayFromZero), Currency);

    public static Money operator +(Money a, Money b)
    {
        EnsureSameCurrency(a, b);
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money operator *(Money ratePerKm, decimal distanceKm) =>
        new(ratePerKm.Amount * distanceKm, ratePerKm.Currency);

    private static void EnsureSameCurrency(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException("Currency mismatch.");
    }
}
