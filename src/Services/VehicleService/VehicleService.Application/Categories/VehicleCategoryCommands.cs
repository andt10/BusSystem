using FluentValidation;
using MediatR;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;

namespace VehicleService.Application.Categories;

public sealed record ListVehicleCategoriesQuery : IRequest<IReadOnlyList<VehicleCategoryDto>>;
public sealed record GetVehicleCategoryQuery(Guid Id) : IRequest<VehicleCategoryDto?>;
public sealed record CreateVehicleCategoryCommand(string Code, string Name, int DefaultCapacity, string? Description) : IRequest<Guid>;
public sealed record UpdateVehicleCategoryCommand(Guid Id, string Code, string Name, int DefaultCapacity, string? Description) : IRequest<bool>;
public sealed record DeleteVehicleCategoryCommand(Guid Id) : IRequest<bool>;

public sealed class CreateVehicleCategoryCommandValidator : AbstractValidator<CreateVehicleCategoryCommand>
{
    public CreateVehicleCategoryCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DefaultCapacity).GreaterThan(0);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public sealed class UpdateVehicleCategoryCommandValidator : AbstractValidator<UpdateVehicleCategoryCommand>
{
    public UpdateVehicleCategoryCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DefaultCapacity).GreaterThan(0);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public sealed class VehicleCategoryCommandHandlers(
    IVehicleCategoryRepository categories,
    IUnitOfWork uow)
    : IRequestHandler<ListVehicleCategoriesQuery, IReadOnlyList<VehicleCategoryDto>>,
        IRequestHandler<GetVehicleCategoryQuery, VehicleCategoryDto?>,
        IRequestHandler<CreateVehicleCategoryCommand, Guid>,
        IRequestHandler<UpdateVehicleCategoryCommand, bool>,
        IRequestHandler<DeleteVehicleCategoryCommand, bool>
{
    public async Task<IReadOnlyList<VehicleCategoryDto>> Handle(ListVehicleCategoriesQuery request, CancellationToken cancellationToken)
    {
        var items = await categories.ListAsync(cancellationToken);
        return items.Select(VehicleCategoryMapping.ToDto).ToList();
    }

    public async Task<VehicleCategoryDto?> Handle(GetVehicleCategoryQuery request, CancellationToken cancellationToken)
    {
        var item = await categories.GetByIdAsync(request.Id, cancellationToken);
        return item is null ? null : VehicleCategoryMapping.ToDto(item);
    }

    public async Task<Guid> Handle(CreateVehicleCategoryCommand request, CancellationToken cancellationToken)
    {
        var existing = await categories.GetByCodeAsync(request.Code, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Category code already exists.");

        var category = VehicleCategory.Create(request.Code, request.Name, request.DefaultCapacity, request.Description);
        await categories.AddAsync(category, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return category.Id;
    }

    public async Task<bool> Handle(UpdateVehicleCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(request.Id, cancellationToken);
        if (category is null)
            return false;

        var codeOwner = await categories.GetByCodeAsync(request.Code, cancellationToken);
        if (codeOwner is not null && codeOwner.Id != request.Id)
            throw new InvalidOperationException("Category code already exists.");

        category.Update(request.Code, request.Name, request.DefaultCapacity, request.Description);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteVehicleCategoryCommand request, CancellationToken cancellationToken)
    {
        if (await categories.HasVehiclesAsync(request.Id, cancellationToken))
            throw new InvalidOperationException("Cannot delete category with assigned vehicles.");

        var deleted = await categories.DeleteAsync(request.Id, cancellationToken);
        if (!deleted)
            return false;

        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
