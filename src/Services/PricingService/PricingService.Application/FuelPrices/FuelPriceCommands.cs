using FluentValidation;
using MediatR;
using PricingService.Application;
using PricingService.Domain;
using PricingService.Domain.FuelPrices;

namespace PricingService.Application.FuelPrices;

public sealed record CreateFuelPriceCommand(DateOnly Date, decimal PricePerLiter, string FuelType, string Source)
    : IRequest<Guid>;

public sealed record DeleteFuelPriceCommand(Guid Id) : IRequest<bool>;

public sealed record ListFuelPricesQuery() : IRequest<IReadOnlyList<FuelPriceDto>>;

public sealed record GetLatestFuelPriceQuery(DateOnly AsOf) : IRequest<FuelPriceDto?>;

public sealed class CreateFuelPriceCommandValidator : AbstractValidator<CreateFuelPriceCommand>
{
    public CreateFuelPriceCommandValidator()
    {
        RuleFor(x => x.PricePerLiter).GreaterThan(0);
        RuleFor(x => x.FuelType).NotEmpty();
        RuleFor(x => x.Source).NotEmpty();
    }
}

public sealed class FuelPriceHandlers(
    IFuelPriceRepository fuelPrices,
    IPricingUnitOfWork unitOfWork)
    : IRequestHandler<CreateFuelPriceCommand, Guid>,
        IRequestHandler<DeleteFuelPriceCommand, bool>,
        IRequestHandler<ListFuelPricesQuery, IReadOnlyList<FuelPriceDto>>,
        IRequestHandler<GetLatestFuelPriceQuery, FuelPriceDto?>
{
    public async Task<Guid> Handle(CreateFuelPriceCommand request, CancellationToken cancellationToken)
    {
        var entity = FuelPrice.Create(request.Date, request.PricePerLiter, request.FuelType, request.Source);
        await fuelPrices.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<bool> Handle(DeleteFuelPriceCommand request, CancellationToken cancellationToken)
    {
        var entity = await fuelPrices.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        await fuelPrices.DeleteAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<FuelPriceDto>> Handle(ListFuelPricesQuery request, CancellationToken cancellationToken)
    {
        var list = await fuelPrices.ListAsync(cancellationToken);
        return list.Select(Map).ToList();
    }

    public async Task<FuelPriceDto?> Handle(GetLatestFuelPriceQuery request, CancellationToken cancellationToken)
    {
        var entity = await fuelPrices.GetLatestOnOrBeforeAsync(request.AsOf, cancellationToken);
        return entity is null ? null : Map(entity);
    }

    internal static FuelPriceDto Map(FuelPrice f) =>
        new(f.Id, f.Date, f.PricePerLiter, f.FuelType, f.Source, f.CreatedAt);
}
