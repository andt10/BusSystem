using BookingService.Domain;
using BookingService.Domain.VehicleRequests;
using Bus.BuildingBlocks.Contracts.Enums;
using FluentValidation;
using MediatR;

namespace BookingService.Application.VehicleRequests;

public sealed record CreateVehicleRequestCommand(
    Guid RequestedByUserId,
    VehicleType VehicleType,
    int Quantity,
    DateOnly DateNeeded,
    string Purpose) : IRequest<Guid>;

public sealed class CreateVehicleRequestCommandValidator : AbstractValidator<CreateVehicleRequestCommand>
{
    public CreateVehicleRequestCommandValidator()
    {
        RuleFor(x => x.RequestedByUserId).NotEmpty();
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(1).LessThanOrEqualTo(50);
        RuleFor(x => x.Purpose).NotEmpty().MaximumLength(500);
    }
}

public sealed class CreateVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<CreateVehicleRequestCommand, Guid>
{
    public async Task<Guid> Handle(CreateVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = VehicleRequest.Create(
            request.RequestedByUserId,
            request.VehicleType,
            request.Quantity,
            request.DateNeeded,
            request.Purpose);
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }
}

public sealed record UpdateVehicleRequestCommand(
    Guid Id,
    Guid ActorUserId,
    bool IsAdmin,
    VehicleType VehicleType,
    int Quantity,
    DateOnly DateNeeded,
    string Purpose) : IRequest<bool>;

public sealed class UpdateVehicleRequestCommandValidator : AbstractValidator<UpdateVehicleRequestCommand>
{
    public UpdateVehicleRequestCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(1).LessThanOrEqualTo(50);
        RuleFor(x => x.Purpose).NotEmpty().MaximumLength(500);
    }
}

public sealed class UpdateVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<UpdateVehicleRequestCommand, bool>
{
    public async Task<bool> Handle(UpdateVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;
        if (!request.IsAdmin && entity.RequestedByUserId != request.ActorUserId)
            return false;

        entity.Update(request.VehicleType, request.Quantity, request.DateNeeded, request.Purpose);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed record DeleteVehicleRequestCommand(Guid Id, Guid ActorUserId, bool IsAdmin) : IRequest<bool>;

public sealed class DeleteVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<DeleteVehicleRequestCommand, bool>
{
    public async Task<bool> Handle(DeleteVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;
        if (!request.IsAdmin && entity.RequestedByUserId != request.ActorUserId)
            return false;
        if (entity.Status != VehicleRequestStatus.Pending)
            throw new InvalidOperationException("Only pending requests can be deleted.");

        var deleted = await repository.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed record GetVehicleRequestQuery(Guid Id, Guid ActorUserId, bool IsAdmin) : IRequest<VehicleRequestDto?>;

public sealed class GetVehicleRequestQueryHandler(IVehicleRequestRepository repository)
    : IRequestHandler<GetVehicleRequestQuery, VehicleRequestDto?>
{
    public async Task<VehicleRequestDto?> Handle(GetVehicleRequestQuery request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return null;
        if (!request.IsAdmin && entity.RequestedByUserId != request.ActorUserId)
            return null;
        return VehicleRequestMapper.ToDto(entity);
    }
}

public sealed record ListVehicleRequestsQuery(
    Guid ActorUserId,
    bool IsAdmin,
    VehicleRequestStatus? Status,
    int Page,
    int PageSize) : IRequest<VehicleRequestListResult>;

public sealed class ListVehicleRequestsQueryHandler(IVehicleRequestRepository repository)
    : IRequestHandler<ListVehicleRequestsQuery, VehicleRequestListResult>
{
    public async Task<VehicleRequestListResult> Handle(ListVehicleRequestsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page <= 0 ? 1 : request.Page;
        var pageSize = request.PageSize <= 0 ? 20 : Math.Min(request.PageSize, 100);
        var userFilter = request.IsAdmin ? (Guid?)null : request.ActorUserId;
        var (items, total) = await repository.ListAsync(userFilter, request.Status, page, pageSize, cancellationToken);
        return new VehicleRequestListResult(
            items.Select(VehicleRequestMapper.ToDto).ToList(),
            total,
            page,
            pageSize);
    }
}

public sealed record ApproveVehicleRequestCommand(Guid Id, Guid ManagerUserId) : IRequest<bool>;

public sealed class ApproveVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<ApproveVehicleRequestCommand, bool>
{
    public async Task<bool> Handle(ApproveVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        entity.ApproveByManager(request.ManagerUserId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed record RejectVehicleRequestCommand(Guid Id, Guid ManagerUserId, string? Reason) : IRequest<bool>;

public sealed class RejectVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<RejectVehicleRequestCommand, bool>
{
    public async Task<bool> Handle(RejectVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        entity.Reject(request.ManagerUserId, request.Reason);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed record AssignVehicleRequestCommand(Guid Id, Guid VehicleId) : IRequest<bool>;

public sealed class AssignVehicleRequestCommandValidator : AbstractValidator<AssignVehicleRequestCommand>
{
    public AssignVehicleRequestCommandValidator() => RuleFor(x => x.VehicleId).NotEmpty();
}

public sealed class AssignVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<AssignVehicleRequestCommand, bool>
{
    public async Task<bool> Handle(AssignVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        entity.AssignVehicle(request.VehicleId);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed record CompleteVehicleRequestCommand(Guid Id) : IRequest<bool>;

public sealed class CompleteVehicleRequestCommandHandler(
    IVehicleRequestRepository repository,
    IBookingUnitOfWork unitOfWork) : IRequestHandler<CompleteVehicleRequestCommand, bool>
{
    public async Task<bool> Handle(CompleteVehicleRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        entity.Complete();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
