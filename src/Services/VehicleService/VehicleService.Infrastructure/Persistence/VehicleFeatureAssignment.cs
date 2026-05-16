using VehicleService.Domain.Fleet;

namespace VehicleService.Infrastructure.Persistence;

public sealed class VehicleFeatureAssignment
{
    public Guid VehicleId { get; set; }
    public Guid FeatureId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public VehicleFeature Feature { get; set; } = null!;
}
