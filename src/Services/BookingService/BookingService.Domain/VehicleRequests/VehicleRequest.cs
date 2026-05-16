using Bus.BuildingBlocks.Contracts.Enums;

namespace BookingService.Domain.VehicleRequests;

public sealed class VehicleRequest
{
    private VehicleRequest()
    {
    }

    public Guid Id { get; private set; }
    public Guid RequestedByUserId { get; private set; }
    public VehicleType VehicleType { get; private set; }
    public int Quantity { get; private set; }
    public DateOnly DateNeeded { get; private set; }
    public string Purpose { get; private set; } = null!;
    public VehicleRequestStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }
    public Guid? AssignedVehicleId { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public DateTimeOffset? RejectedAt { get; private set; }
    public DateTimeOffset? AssignedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public static VehicleRequest Create(
        Guid requestedByUserId,
        VehicleType vehicleType,
        int quantity,
        DateOnly dateNeeded,
        string purpose)
    {
        if (requestedByUserId == Guid.Empty)
            throw new ArgumentException("User is required.", nameof(requestedByUserId));
        if (quantity < 1)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        if (string.IsNullOrWhiteSpace(purpose))
            throw new ArgumentException("Purpose is required.", nameof(purpose));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dateNeeded < today)
            throw new ArgumentException("Date needed cannot be in the past.", nameof(dateNeeded));

        return new VehicleRequest
        {
            Id = Guid.NewGuid(),
            RequestedByUserId = requestedByUserId,
            VehicleType = vehicleType,
            Quantity = quantity,
            DateNeeded = dateNeeded,
            Purpose = purpose.Trim(),
            Status = VehicleRequestStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(VehicleType vehicleType, int quantity, DateOnly dateNeeded, string purpose)
    {
        EnsureStatus(VehicleRequestStatus.Pending);
        if (quantity < 1)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        if (string.IsNullOrWhiteSpace(purpose))
            throw new ArgumentException("Purpose is required.", nameof(purpose));

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dateNeeded < today)
            throw new ArgumentException("Date needed cannot be in the past.", nameof(dateNeeded));

        VehicleType = vehicleType;
        Quantity = quantity;
        DateNeeded = dateNeeded;
        Purpose = purpose.Trim();
    }

    public void ApproveByManager(Guid managerUserId)
    {
        EnsureStatus(VehicleRequestStatus.Pending);
        if (managerUserId == Guid.Empty)
            throw new ArgumentException("Manager is required.", nameof(managerUserId));

        Status = VehicleRequestStatus.ApprovedByManager;
        ApprovedByUserId = managerUserId;
        ApprovedAt = DateTimeOffset.UtcNow;
    }

    public void Reject(Guid managerUserId, string? reason)
    {
        if (Status is not (VehicleRequestStatus.Pending or VehicleRequestStatus.ApprovedByManager))
            throw new InvalidOperationException("Only pending or manager-approved requests can be rejected.");

        Status = VehicleRequestStatus.Rejected;
        ApprovedByUserId = managerUserId;
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        RejectedAt = DateTimeOffset.UtcNow;
    }

    public void AssignVehicle(Guid vehicleId)
    {
        EnsureStatus(VehicleRequestStatus.ApprovedByManager);
        if (vehicleId == Guid.Empty)
            throw new ArgumentException("Vehicle is required.", nameof(vehicleId));

        AssignedVehicleId = vehicleId;
        Status = VehicleRequestStatus.AssignedVehicle;
        AssignedAt = DateTimeOffset.UtcNow;
    }

    public void Complete()
    {
        EnsureStatus(VehicleRequestStatus.AssignedVehicle);
        Status = VehicleRequestStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureStatus(VehicleRequestStatus expected)
    {
        if (Status != expected)
            throw new InvalidOperationException($"Request must be {expected} but is {Status}.");
    }
}
