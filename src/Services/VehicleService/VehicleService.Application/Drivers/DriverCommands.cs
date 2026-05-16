using FluentValidation;
using MediatR;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;

namespace VehicleService.Application.Drivers;

public sealed record DriverDto(Guid Id, string FullName, string LicenseNumber, string Phone, DriverStatus Status);
public sealed record CreateDriverCommand(string FullName, string LicenseNumber, string Phone) : IRequest<Guid>;
public sealed record UpdateDriverCommand(Guid Id, string FullName, string LicenseNumber, string Phone, DriverStatus Status) : IRequest<bool>;
public sealed record DeleteDriverCommand(Guid Id) : IRequest<bool>;
public sealed record ListDriversQuery(DriverStatus? Status) : IRequest<IReadOnlyList<DriverDto>>;
public sealed record ListAvailableDriversQuery(DateOnly Date) : IRequest<IReadOnlyList<DriverDto>>;

public sealed class CreateDriverCommandValidator : AbstractValidator<CreateDriverCommand>
{
    public CreateDriverCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.LicenseNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(30);
    }
}

public sealed class DriverCommandHandlers(
    IDriverRepository drivers,
    IUnitOfWork uow) :
    IRequestHandler<CreateDriverCommand, Guid>,
    IRequestHandler<UpdateDriverCommand, bool>,
    IRequestHandler<DeleteDriverCommand, bool>,
    IRequestHandler<ListDriversQuery, IReadOnlyList<DriverDto>>,
    IRequestHandler<ListAvailableDriversQuery, IReadOnlyList<DriverDto>>
{
    public async Task<Guid> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = Driver.Create(request.FullName, request.LicenseNumber, request.Phone);
        await drivers.AddAsync(driver, cancellationToken);
        await uow.SaveChangesAsync(cancellationToken);
        return driver.Id;
    }

    public async Task<bool> Handle(UpdateDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.Id, cancellationToken);
        if (driver is null)
            return false;
        driver.Update(request.FullName, request.LicenseNumber, request.Phone, request.Status);
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> Handle(DeleteDriverCommand request, CancellationToken cancellationToken)
    {
        var ok = await drivers.DeleteAsync(request.Id, cancellationToken);
        if (!ok)
            return false;
        await uow.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<DriverDto>> Handle(ListDriversQuery request, CancellationToken cancellationToken)
    {
        var list = await drivers.ListAsync(request.Status, cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<DriverDto>> Handle(ListAvailableDriversQuery request, CancellationToken cancellationToken)
    {
        var list = await drivers.ListAvailableAsync(request.Date, cancellationToken);
        return list.Select(ToDto).ToList();
    }

    private static DriverDto ToDto(Driver d) => new(d.Id, d.FullName, d.LicenseNumber, d.Phone, d.Status);
}
