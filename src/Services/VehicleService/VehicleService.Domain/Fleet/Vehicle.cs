namespace VehicleService.Domain.Fleet;

public sealed class Vehicle
{
    private readonly List<Guid> _featureIds = [];

    private Vehicle()
    {
    }

    public Guid Id { get; private set; }
    public string PlateNumber { get; private set; } = null!;
    public int YearOfManufacture { get; private set; }
    public int Capacity { get; private set; }
    public VehicleStatus Status { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid SupplierId { get; private set; }
    public string? ImagePath { get; private set; }
    public IReadOnlyCollection<Guid> FeatureIds => _featureIds;

    public static Vehicle Create(
        string plateNumber,
        int yearOfManufacture,
        int capacity,
        Guid categoryId,
        Guid supplierId,
        IEnumerable<Guid>? featureIds = null,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new ArgumentException("Plate number required", nameof(plateNumber));
        if (yearOfManufacture < 1990 || yearOfManufacture > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(yearOfManufacture));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        var vehicle = new Vehicle
        {
            Id = id ?? Guid.NewGuid(),
            PlateNumber = plateNumber.Trim().ToUpperInvariant(),
            YearOfManufacture = yearOfManufacture,
            Capacity = capacity,
            Status = VehicleStatus.Active,
            CategoryId = categoryId,
            SupplierId = supplierId
        };

        if (featureIds is not null)
            vehicle.SetFeatures(featureIds);

        return vehicle;
    }

    public void Update(
        string plateNumber,
        int yearOfManufacture,
        int capacity,
        Guid categoryId,
        Guid supplierId,
        IEnumerable<Guid>? featureIds)
    {
        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new ArgumentException("Plate number required", nameof(plateNumber));
        if (yearOfManufacture < 1990 || yearOfManufacture > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(yearOfManufacture));
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        PlateNumber = plateNumber.Trim().ToUpperInvariant();
        YearOfManufacture = yearOfManufacture;
        Capacity = capacity;
        CategoryId = categoryId;
        SupplierId = supplierId;
        SetFeatures(featureIds ?? []);
    }

    public void SetStatus(VehicleStatus status) => Status = status;

    public void SetImagePath(string? imagePath) => ImagePath = imagePath;

    public void SetFeatures(IEnumerable<Guid> featureIds)
    {
        _featureIds.Clear();
        _featureIds.AddRange(featureIds.Distinct());
    }
}
