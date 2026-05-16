using MediatR;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Application.Suppliers;

public sealed record ListSuppliersQuery : IRequest<IReadOnlyList<SupplierDto>>;
public sealed record GetSupplierQuery(Guid Id) : IRequest<SupplierDto?>;
public sealed record CreateSupplierCommand(string Name, string ContractNo, decimal FuelAdjustmentCoefficient) : IRequest<Guid>;
public sealed record UpdateSupplierCommand(Guid Id, string Name, string ContractNo, decimal FuelAdjustmentCoefficient) : IRequest<bool>;
public sealed record DeleteSupplierCommand(Guid Id) : IRequest<bool>;
public sealed record CreatePricingTierCommand(
    Guid SupplierId,
    VehicleType VehicleType,
    decimal RatePerKmVnd,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo) : IRequest<Guid>;
public sealed record UpdatePricingTierCommand(
    Guid TierId,
    VehicleType VehicleType,
    decimal RatePerKmVnd,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo) : IRequest<bool>;
public sealed record DeletePricingTierCommand(Guid TierId) : IRequest<bool>;

public sealed class SupplierCommandHandlers(ISupplierRepository repo, Domain.IUnitOfWork uow)
    : IRequestHandler<ListSuppliersQuery, IReadOnlyList<SupplierDto>>,
        IRequestHandler<GetSupplierQuery, SupplierDto?>,
        IRequestHandler<CreateSupplierCommand, Guid>,
        IRequestHandler<UpdateSupplierCommand, bool>,
        IRequestHandler<DeleteSupplierCommand, bool>,
        IRequestHandler<CreatePricingTierCommand, Guid>,
        IRequestHandler<UpdatePricingTierCommand, bool>,
        IRequestHandler<DeletePricingTierCommand, bool>
{
    public async Task<IReadOnlyList<SupplierDto>> Handle(ListSuppliersQuery request, CancellationToken cancellationToken)
    {
        var items = await repo.ListAsync(cancellationToken);
        return items.Select(SupplierMapping.ToDto).ToList();
    }

    public async Task<SupplierDto?> Handle(GetSupplierQuery request, CancellationToken cancellationToken)
    {
        var supplier = await repo.GetWithTiersAsync(request.Id, cancellationToken);
        return supplier is null ? null : SupplierMapping.ToDto(supplier);
    }

    public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = Supplier.Create(request.Name, request.ContractNo, request.FuelAdjustmentCoefficient);
        await repo.AddAsync(supplier, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return supplier.Id;
    }

    public async Task<bool> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await repo.GetWithTiersAsync(request.Id, cancellationToken);
        if (supplier is null)
            return false;

        supplier.Update(request.Name, request.ContractNo, request.FuelAdjustmentCoefficient);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var deleted = await repo.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Guid> Handle(CreatePricingTierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await repo.GetWithTiersAsync(request.SupplierId, cancellationToken);
        if (supplier is null)
            throw new InvalidOperationException("Supplier not found.");

        supplier.AddTier(request.VehicleType, request.RatePerKmVnd, request.EffectiveFrom, request.EffectiveTo);
        await uow.SaveChangesAsync(cancellationToken);
        return supplier.PricingTiers.Last().Id;
    }

    public async Task<bool> Handle(UpdatePricingTierCommand request, CancellationToken cancellationToken)
    {
        var tier = await repo.GetTierByIdAsync(request.TierId, cancellationToken);
        if (tier is null)
            return false;

        tier.Update(request.VehicleType, request.RatePerKmVnd, request.EffectiveFrom, request.EffectiveTo);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeletePricingTierCommand request, CancellationToken cancellationToken)
    {
        var deleted = await repo.DeleteTierAsync(request.TierId, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
