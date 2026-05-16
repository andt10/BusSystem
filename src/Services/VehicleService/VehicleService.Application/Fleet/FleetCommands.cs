using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Events;
using FluentValidation;
using MassTransit;
using MediatR;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Application.Fleet;

public sealed record ListVehicleFeaturesQuery : IRequest<IReadOnlyList<VehicleFeatureDto>>;
public sealed record ListFleetVehiclesQuery(Guid? CategoryId, Guid? SupplierId, VehicleStatus? Status) : IRequest<IReadOnlyList<VehicleDto>>;
public sealed record GetFleetVehicleQuery(Guid Id) : IRequest<VehicleDto?>;
public sealed record ListAvailableFleetVehiclesQuery(DateOnly Date, Guid? CategoryId) : IRequest<IReadOnlyList<AvailableVehicleDto>>;
public sealed record CreateFleetVehicleCommand(
    string PlateNumber,
    int YearOfManufacture,
    int Capacity,
    Guid CategoryId,
    Guid SupplierId,
    IReadOnlyList<Guid> FeatureIds) : IRequest<Guid>;
public sealed record UpdateFleetVehicleCommand(
    Guid Id,
    string PlateNumber,
    int YearOfManufacture,
    int Capacity,
    Guid CategoryId,
    Guid SupplierId,
    IReadOnlyList<Guid> FeatureIds) : IRequest<bool>;
public sealed record DeleteFleetVehicleCommand(Guid Id) : IRequest<bool>;
public sealed record UpdateFleetVehicleStatusCommand(Guid Id, VehicleStatus Status) : IRequest<bool>;
public sealed record UploadFleetVehicleImageCommand(Guid Id, Stream Content, string FileName) : IRequest<string?>;

public sealed class CreateFleetVehicleCommandValidator : AbstractValidator<CreateFleetVehicleCommand>
{
    public CreateFleetVehicleCommandValidator()
    {
        RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(20);
        RuleFor(x => x.YearOfManufacture).InclusiveBetween(1990, DateTime.UtcNow.Year + 1);
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.SupplierId).NotEmpty();
    }
}

public sealed class UpdateFleetVehicleStatusCommandValidator : AbstractValidator<UpdateFleetVehicleStatusCommand>
{
    public UpdateFleetVehicleStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}

public sealed class FleetCommandHandlers(
    IVehicleRepository vehicles,
    IVehicleCategoryRepository categories,
    IVehicleFeatureRepository features,
    ISupplierRepository suppliers,
    IMaintenanceRecordRepository maintenance,
    IUnitOfWork uow,
    IPublishEndpoint publishEndpoint,
    IVehicleImageStorage imageStorage)
    : IRequestHandler<ListVehicleFeaturesQuery, IReadOnlyList<VehicleFeatureDto>>,
        IRequestHandler<ListFleetVehiclesQuery, IReadOnlyList<VehicleDto>>,
        IRequestHandler<GetFleetVehicleQuery, VehicleDto?>,
        IRequestHandler<ListAvailableFleetVehiclesQuery, IReadOnlyList<AvailableVehicleDto>>,
        IRequestHandler<CreateFleetVehicleCommand, Guid>,
        IRequestHandler<UpdateFleetVehicleCommand, bool>,
        IRequestHandler<DeleteFleetVehicleCommand, bool>,
        IRequestHandler<UpdateFleetVehicleStatusCommand, bool>,
        IRequestHandler<UploadFleetVehicleImageCommand, string?>
{
    public async Task<IReadOnlyList<VehicleFeatureDto>> Handle(ListVehicleFeaturesQuery request, CancellationToken cancellationToken)
    {
        var items = await features.ListAsync(cancellationToken);
        return items.Select(FleetMapping.ToFeatureDto).ToList();
    }

    public async Task<IReadOnlyList<VehicleDto>> Handle(ListFleetVehiclesQuery request, CancellationToken cancellationToken)
    {
        var list = await vehicles.ListAsync(request.CategoryId, request.SupplierId, request.Status, cancellationToken);
        return await MapManyAsync(list, cancellationToken);
    }

    public async Task<VehicleDto?> Handle(GetFleetVehicleQuery request, CancellationToken cancellationToken)
    {
        var vehicle = await vehicles.GetByIdAsync(request.Id, cancellationToken);
        return vehicle is null ? null : await MapOneAsync(vehicle, cancellationToken);
    }

    public async Task<IReadOnlyList<AvailableVehicleDto>> Handle(ListAvailableFleetVehiclesQuery request, CancellationToken cancellationToken)
    {
        var list = await vehicles.ListAvailableAsync(request.Date, request.CategoryId, cancellationToken);
        var categoryCache = new Dictionary<Guid, VehicleCategory>();
        var result = new List<AvailableVehicleDto>();

        foreach (var vehicle in list)
        {
            if (!categoryCache.TryGetValue(vehicle.CategoryId, out var category))
            {
                category = await categories.GetByIdAsync(vehicle.CategoryId, cancellationToken)
                           ?? throw new InvalidOperationException("Category missing for vehicle.");
                categoryCache[vehicle.CategoryId] = category;
            }

            result.Add(FleetMapping.ToAvailableDto(vehicle, category));
        }

        return result;
    }

    public async Task<Guid> Handle(CreateFleetVehicleCommand request, CancellationToken cancellationToken)
    {
        await EnsureReferencesAsync(request.CategoryId, request.SupplierId, request.FeatureIds, cancellationToken);

        var existing = await vehicles.GetByPlateAsync(request.PlateNumber, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Plate number already exists.");

        var vehicle = Vehicle.Create(
            request.PlateNumber,
            request.YearOfManufacture,
            request.Capacity,
            request.CategoryId,
            request.SupplierId,
            request.FeatureIds);

        await vehicles.AddAsync(vehicle, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return vehicle.Id;
    }

    public async Task<bool> Handle(UpdateFleetVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await vehicles.GetByIdAsync(request.Id, cancellationToken);
        if (vehicle is null)
            return false;

        await EnsureReferencesAsync(request.CategoryId, request.SupplierId, request.FeatureIds, cancellationToken);

        var plateOwner = await vehicles.GetByPlateAsync(request.PlateNumber, cancellationToken);
        if (plateOwner is not null && plateOwner.Id != request.Id)
            throw new InvalidOperationException("Plate number already exists.");

        vehicle.Update(
            request.PlateNumber,
            request.YearOfManufacture,
            request.Capacity,
            request.CategoryId,
            request.SupplierId,
            request.FeatureIds);

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteFleetVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await vehicles.GetByIdAsync(request.Id, cancellationToken);
        if (vehicle is null)
            return false;

        if (!string.IsNullOrEmpty(vehicle.ImagePath))
            await imageStorage.DeleteAsync(vehicle.ImagePath, cancellationToken);

        var deleted = await vehicles.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(UpdateFleetVehicleStatusCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await vehicles.GetByIdAsync(request.Id, cancellationToken);
        if (vehicle is null)
            return false;

        var previous = vehicle.Status;
        vehicle.SetStatus(request.Status);
        await uow.SaveChangesAsync(cancellationToken);

        if (previous != request.Status)
        {
            await publishEndpoint.Publish(
                new VehicleStatusChangedIntegrationEvent(
                    vehicle.Id,
                    vehicle.PlateNumber,
                    ToContractStatus(request.Status),
                    DateTimeOffset.UtcNow),
                cancellationToken);
        }

        return true;
    }

    public async Task<string?> Handle(UploadFleetVehicleImageCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await vehicles.GetByIdAsync(request.Id, cancellationToken);
        if (vehicle is null)
            return null;

        if (!string.IsNullOrEmpty(vehicle.ImagePath))
            await imageStorage.DeleteAsync(vehicle.ImagePath, cancellationToken);

        var path = await imageStorage.SaveAsync(request.Id, request.Content, request.FileName, cancellationToken);
        vehicle.SetImagePath(path);
        await uow.SaveChangesAsync(cancellationToken);
        return path;
    }

    private async Task EnsureReferencesAsync(
        Guid categoryId,
        Guid supplierId,
        IReadOnlyList<Guid> featureIds,
        CancellationToken cancellationToken)
    {
        if (await categories.GetByIdAsync(categoryId, cancellationToken) is null)
            throw new InvalidOperationException("Vehicle category not found.");
        if (await suppliers.GetWithTiersAsync(supplierId, cancellationToken) is null)
            throw new InvalidOperationException("Supplier not found.");
        if (featureIds.Count > 0 && !await features.AllExistAsync(featureIds, cancellationToken))
            throw new InvalidOperationException("One or more vehicle features are invalid.");
    }

    private async Task<IReadOnlyList<VehicleDto>> MapManyAsync(IReadOnlyList<Vehicle> list, CancellationToken cancellationToken)
    {
        var result = new List<VehicleDto>();
        foreach (var vehicle in list)
            result.Add(await MapOneAsync(vehicle, cancellationToken));
        return result;
    }

    private async Task<VehicleDto> MapOneAsync(Vehicle vehicle, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(vehicle.CategoryId, cancellationToken);
        var supplier = await suppliers.GetWithTiersAsync(vehicle.SupplierId, cancellationToken);
        var allFeatures = await features.ListAsync(cancellationToken);
        var featureNames = allFeatures
            .Where(f => vehicle.FeatureIds.Contains(f.Id))
            .Select(f => f.Name)
            .ToList();

        var records = await maintenance.ListByVehicleAsync(vehicle.Id, cancellationToken);
        var lastDate = records.Count == 0 ? (DateOnly?)null : records.Max(r => r.ServiceDate);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var (nextDue, alert) = MaintenanceSchedule.Evaluate(lastDate, today);

        return FleetMapping.ToDto(
            vehicle,
            category?.Name ?? string.Empty,
            supplier?.Name ?? string.Empty,
            featureNames,
            lastDate,
            nextDue,
            alert);
    }

    private static VehicleFleetStatus ToContractStatus(VehicleStatus status) => status switch
    {
        VehicleStatus.Active => VehicleFleetStatus.Active,
        VehicleStatus.Maintenance => VehicleFleetStatus.Maintenance,
        VehicleStatus.Retired => VehicleFleetStatus.Retired,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}
