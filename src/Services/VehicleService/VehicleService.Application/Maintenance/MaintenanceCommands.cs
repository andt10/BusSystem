using MediatR;
using VehicleService.Domain.Fleet;

namespace VehicleService.Application.Maintenance;

public sealed record ListMaintenanceRecordsQuery(Guid VehicleId) : IRequest<IReadOnlyList<MaintenanceRecordDto>?>;
public sealed record GetMaintenanceRecordQuery(Guid VehicleId, Guid RecordId) : IRequest<MaintenanceRecordDto?>;
public sealed record CreateMaintenanceRecordCommand(
    Guid VehicleId,
    DateOnly ServiceDate,
    MaintenanceType Type,
    decimal CostVnd,
    string? Notes) : IRequest<Guid?>;
public sealed record UpdateMaintenanceRecordCommand(
    Guid VehicleId,
    Guid RecordId,
    DateOnly ServiceDate,
    MaintenanceType Type,
    decimal CostVnd,
    string? Notes) : IRequest<bool>;
public sealed record DeleteMaintenanceRecordCommand(Guid VehicleId, Guid RecordId) : IRequest<bool>;

public sealed class MaintenanceCommandHandlers(
    IVehicleRepository vehicles,
    IMaintenanceRecordRepository maintenance,
    Domain.IUnitOfWork uow)
    : IRequestHandler<ListMaintenanceRecordsQuery, IReadOnlyList<MaintenanceRecordDto>?>,
        IRequestHandler<GetMaintenanceRecordQuery, MaintenanceRecordDto?>,
        IRequestHandler<CreateMaintenanceRecordCommand, Guid?>,
        IRequestHandler<UpdateMaintenanceRecordCommand, bool>,
        IRequestHandler<DeleteMaintenanceRecordCommand, bool>
{
    public async Task<IReadOnlyList<MaintenanceRecordDto>?> Handle(
        ListMaintenanceRecordsQuery request,
        CancellationToken cancellationToken)
    {
        if (await vehicles.GetByIdAsync(request.VehicleId, cancellationToken) is null)
            return null;

        var items = await maintenance.ListByVehicleAsync(request.VehicleId, cancellationToken);
        return items.Select(MaintenanceMapping.ToDto).ToList();
    }

    public async Task<MaintenanceRecordDto?> Handle(
        GetMaintenanceRecordQuery request,
        CancellationToken cancellationToken)
    {
        var record = await maintenance.GetByIdAsync(request.VehicleId, request.RecordId, cancellationToken);
        return record is null ? null : MaintenanceMapping.ToDto(record);
    }

    public async Task<Guid?> Handle(CreateMaintenanceRecordCommand request, CancellationToken cancellationToken)
    {
        if (await vehicles.GetByIdAsync(request.VehicleId, cancellationToken) is null)
            return null;

        var record = MaintenanceRecord.Create(
            request.VehicleId,
            request.ServiceDate,
            request.Type,
            request.CostVnd,
            request.Notes);
        await maintenance.AddAsync(record, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return record.Id;
    }

    public async Task<bool> Handle(UpdateMaintenanceRecordCommand request, CancellationToken cancellationToken)
    {
        var record = await maintenance.GetByIdAsync(request.VehicleId, request.RecordId, cancellationToken);
        if (record is null)
            return false;

        record.Update(request.ServiceDate, request.Type, request.CostVnd, request.Notes);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteMaintenanceRecordCommand request, CancellationToken cancellationToken)
    {
        var deleted = await maintenance.DeleteAsync(request.VehicleId, request.RecordId, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
