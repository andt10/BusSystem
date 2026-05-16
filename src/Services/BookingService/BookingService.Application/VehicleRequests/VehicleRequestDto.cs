using Bus.BuildingBlocks.Contracts.Enums;
using BookingService.Domain.VehicleRequests;

namespace BookingService.Application.VehicleRequests;

public sealed record VehicleRequestDto(
    Guid Id,
    Guid RequestedByUserId,
    VehicleType VehicleType,
    int Quantity,
    DateOnly DateNeeded,
    string Purpose,
    VehicleRequestStatus Status,
    string? RejectionReason,
    Guid? AssignedVehicleId,
    Guid? ApprovedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? RejectedAt,
    DateTimeOffset? AssignedAt,
    DateTimeOffset? CompletedAt,
    IReadOnlyList<VehicleRequestTimelineStepDto> Timeline);

public sealed record VehicleRequestTimelineStepDto(
    VehicleRequestStatus Status,
    string Label,
    bool IsCompleted,
    bool IsCurrent,
    DateTimeOffset? OccurredAt);

public sealed record VehicleRequestListResult(
    IReadOnlyList<VehicleRequestDto> Items,
    int TotalCount,
    int Page,
    int PageSize);

public static class VehicleRequestMapper
{
    public static VehicleRequestDto ToDto(VehicleRequest r) =>
        new(
            r.Id,
            r.RequestedByUserId,
            r.VehicleType,
            r.Quantity,
            r.DateNeeded,
            r.Purpose,
            r.Status,
            r.RejectionReason,
            r.AssignedVehicleId,
            r.ApprovedByUserId,
            r.CreatedAt,
            r.ApprovedAt,
            r.RejectedAt,
            r.AssignedAt,
            r.CompletedAt,
            BuildTimeline(r));

    private static IReadOnlyList<VehicleRequestTimelineStepDto> BuildTimeline(VehicleRequest r)
    {
        if (r.Status == VehicleRequestStatus.Rejected)
        {
            return
            [
                new(VehicleRequestStatus.Pending, "Chờ duyệt", true, false, r.CreatedAt),
                new(VehicleRequestStatus.Rejected, "Từ chối", true, true, r.RejectedAt)
            ];
        }

        var steps = new (VehicleRequestStatus Status, string Label, DateTimeOffset? At)[]
        {
            (VehicleRequestStatus.Pending, "Chờ duyệt", r.CreatedAt),
            (VehicleRequestStatus.ApprovedByManager, "Quản lý duyệt", r.ApprovedAt),
            (VehicleRequestStatus.AssignedVehicle, "Phân xe", r.AssignedAt),
            (VehicleRequestStatus.Completed, "Hoàn thành", r.CompletedAt)
        };

        var statusOrder = new[] { VehicleRequestStatus.Pending, VehicleRequestStatus.ApprovedByManager, VehicleRequestStatus.AssignedVehicle, VehicleRequestStatus.Completed };
        var currentIndex = Array.IndexOf(statusOrder, r.Status);

        return steps.Select(s =>
        {
            var stepIndex = Array.IndexOf(statusOrder, s.Status);
            var isCurrent = r.Status == s.Status;
            var isCompleted = stepIndex < currentIndex || (s.At.HasValue && !isCurrent);
            if (s.Status == VehicleRequestStatus.Pending)
                isCompleted = true;

            return new VehicleRequestTimelineStepDto(s.Status, s.Label, isCompleted, isCurrent, s.At);
        }).ToList();
    }
}
