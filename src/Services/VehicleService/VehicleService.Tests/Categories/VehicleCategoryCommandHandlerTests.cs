using Moq;
using VehicleService.Application.Categories;
using VehicleService.Domain;
using VehicleService.Domain.Fleet;

namespace VehicleService.Tests.Categories;

public sealed class VehicleCategoryCommandHandlerTests
{
    private readonly Mock<IVehicleCategoryRepository> _categories = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly VehicleCategoryCommandHandlers _handlers;

    public VehicleCategoryCommandHandlerTests()
    {
        _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _handlers = new VehicleCategoryCommandHandlers(_categories.Object, _uow.Object);
    }

    [Fact]
    public async Task Create_ReturnsId_WhenCodeIsUnique()
    {
        _categories.Setup(x => x.GetByCodeAsync("MINIBUS", It.IsAny<CancellationToken>())).ReturnsAsync((VehicleCategory?)null);

        var id = await _handlers.Handle(
            new CreateVehicleCategoryCommand("MINIBUS", "Minibus", 16, null),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, id);
        _categories.Verify(x => x.AddAsync(It.IsAny<VehicleCategory>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_Throws_WhenCodeExists()
    {
        _categories.Setup(x => x.GetByCodeAsync("MINIBUS", It.IsAny<CancellationToken>()))
            .ReturnsAsync(VehicleCategory.Create("MINIBUS", "Existing", 10));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _handlers.Handle(new CreateVehicleCategoryCommand("MINIBUS", "Minibus", 16, null), CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsMappedDtos()
    {
        var items = new List<VehicleCategory>
        {
            VehicleCategory.Create("SUV", "SUV", 7)
        };
        _categories.Setup(x => x.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(items);

        var result = await _handlers.Handle(new ListVehicleCategoriesQuery(), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("SUV", result[0].Code);
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenNotFound()
    {
        _categories.Setup(x => x.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var ok = await _handlers.Handle(new DeleteVehicleCategoryCommand(Guid.NewGuid()), CancellationToken.None);

        Assert.False(ok);
    }
}
