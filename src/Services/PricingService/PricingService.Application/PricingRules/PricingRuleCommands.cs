using Bus.BuildingBlocks.Contracts.Enums;
using FluentValidation;
using MediatR;
using PricingService.Application;
using PricingService.Domain;
using PricingService.Domain.PricingRules;

namespace PricingService.Application.PricingRules;

public sealed record CreatePricingRuleCommand(
    string Name,
    Guid? SupplierId,
    RouteType? RouteType,
    VehicleType VehicleType,
    decimal? MinDistanceKm,
    decimal? MaxDistanceKm,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo) : IRequest<Guid>;

public sealed record UpdatePricingRuleCommand(
    Guid Id,
    string Name,
    Guid? SupplierId,
    RouteType? RouteType,
    VehicleType VehicleType,
    decimal? MinDistanceKm,
    decimal? MaxDistanceKm,
    decimal RatePerKmVnd,
    decimal FuelAdjustmentCoefficient,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo) : IRequest<bool>;

public sealed record DeletePricingRuleCommand(Guid Id) : IRequest<bool>;

public sealed record ListPricingRulesQuery() : IRequest<IReadOnlyList<PricingRuleDto>>;

public sealed class CreatePricingRuleCommandValidator : AbstractValidator<CreatePricingRuleCommand>
{
    public CreatePricingRuleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.VehicleType).IsInEnum();
        RuleFor(x => x.RatePerKmVnd).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FuelAdjustmentCoefficient).GreaterThan(0);
    }
}

public sealed class PricingRuleHandlers(
    IPricingRuleRepository rules,
    IPricingUnitOfWork unitOfWork)
    : IRequestHandler<CreatePricingRuleCommand, Guid>,
        IRequestHandler<UpdatePricingRuleCommand, bool>,
        IRequestHandler<DeletePricingRuleCommand, bool>,
        IRequestHandler<ListPricingRulesQuery, IReadOnlyList<PricingRuleDto>>
{
    public async Task<Guid> Handle(CreatePricingRuleCommand request, CancellationToken cancellationToken)
    {
        var entity = PricingRule.Create(
            request.Name,
            request.SupplierId,
            request.RouteType.HasValue ? (int)request.RouteType.Value : null,
            (int)request.VehicleType,
            request.MinDistanceKm,
            request.MaxDistanceKm,
            request.RatePerKmVnd,
            request.FuelAdjustmentCoefficient,
            request.EffectiveFrom,
            request.EffectiveTo);

        await rules.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task<bool> Handle(UpdatePricingRuleCommand request, CancellationToken cancellationToken)
    {
        var entity = await rules.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        entity.Update(
            request.Name,
            request.SupplierId,
            request.RouteType.HasValue ? (int)request.RouteType.Value : null,
            (int)request.VehicleType,
            request.MinDistanceKm,
            request.MaxDistanceKm,
            request.RatePerKmVnd,
            request.FuelAdjustmentCoefficient,
            request.EffectiveFrom,
            request.EffectiveTo);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeletePricingRuleCommand request, CancellationToken cancellationToken)
    {
        var entity = await rules.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
            return false;

        await rules.DeleteAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<PricingRuleDto>> Handle(ListPricingRulesQuery request, CancellationToken cancellationToken)
    {
        var list = await rules.ListAsync(cancellationToken);
        return list.Select(Map).ToList();
    }

    internal static PricingRuleDto Map(PricingRule r) =>
        new(
            r.Id,
            r.Name,
            r.SupplierId,
            r.RouteType.HasValue ? (RouteType)r.RouteType.Value : null,
            (VehicleType)r.VehicleType,
            r.MinDistanceKm,
            r.MaxDistanceKm,
            r.RatePerKmVnd,
            r.FuelAdjustmentCoefficient,
            r.EffectiveFrom,
            r.EffectiveTo);
}
