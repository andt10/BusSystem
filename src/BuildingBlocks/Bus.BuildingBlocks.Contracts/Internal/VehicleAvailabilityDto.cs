namespace Bus.BuildingBlocks.Contracts.Internal;

public sealed record VehicleAvailabilityDto(
    Guid VehicleId,
    DateOnly Date,
    bool IsAvailable,
    string? Reason);
