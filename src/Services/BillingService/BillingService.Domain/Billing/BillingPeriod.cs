using BillingService.Domain.ValueObjects;

namespace BillingService.Domain.Billing;

public sealed class BillingPeriod
{
    private BillingPeriod()
    {
    }

    public Guid Id { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public BillingPeriodStatus Status { get; private set; }
    public decimal TotalCostVnd { get; private set; }
    public DateOnly? FuelPriceDate { get; private set; }
    public decimal? FuelPricePerLiter { get; private set; }
    public string? FuelType { get; private set; }
    public string? FuelPriceSource { get; private set; }
    public Guid SupplierId { get; private set; }
    public ICollection<BillingLine> Lines { get; private set; } = new List<BillingLine>();

    public static BillingPeriod Open(int year, int month, Guid supplierId, FuelPrice fuelPriceSnapshot)
    {
        if (month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month));

        return new BillingPeriod
        {
            Id = Guid.NewGuid(),
            Year = year,
            Month = month,
            Status = BillingPeriodStatus.Draft,
            TotalCostVnd = 0,
            FuelPriceDate = fuelPriceSnapshot.Date,
            FuelPricePerLiter = fuelPriceSnapshot.PricePerLiter,
            FuelType = fuelPriceSnapshot.FuelType,
            FuelPriceSource = fuelPriceSnapshot.Source,
            SupplierId = supplierId,
            Lines = new List<BillingLine>()
        };
    }

    public void AddLine(BillingLine line)
    {
        if (Status != BillingPeriodStatus.Draft)
            throw new InvalidOperationException("Cannot add lines unless draft.");
        if (line.BillingPeriodId != Id)
            throw new ArgumentException("Line period mismatch.", nameof(line));
        Lines.Add(line);
    }

    public void Calculate()
    {
        if (Status != BillingPeriodStatus.Draft)
            throw new InvalidOperationException("Already calculated.");

        var sum = Lines.Aggregate(new Money(0, "VND"), (acc, l) => acc + new Money(l.LineCostVnd, "VND"));
        TotalCostVnd = sum.Round().Amount;
        Status = BillingPeriodStatus.Calculated;
    }

    public void Approve()
    {
        if (Status != BillingPeriodStatus.Calculated)
            throw new InvalidOperationException("Must be calculated before approve.");
        Status = BillingPeriodStatus.Approved;
    }

    public void Close()
    {
        if (Status != BillingPeriodStatus.Approved)
            throw new InvalidOperationException("Must be approved before close.");
        Status = BillingPeriodStatus.Closed;
    }

    public void RemoveLine(Guid lineId)
    {
        if (Status != BillingPeriodStatus.Draft)
            throw new InvalidOperationException("Cannot remove lines unless draft.");

        var line = Lines.FirstOrDefault(l => l.Id == lineId)
                   ?? throw new InvalidOperationException("Line not found.");
        Lines.Remove(line);
    }
}
