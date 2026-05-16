namespace BookingService.Domain.VehicleRequests;

public enum VehicleRequestStatus
{
    Pending = 0,
    ApprovedByManager = 1,
    AssignedVehicle = 2,
    Completed = 3,
    Rejected = 4
}
