using Moq;
using VehicleService.Application.Suppliers;
using VehicleService.Domain;
using VehicleService.Domain.Suppliers;

namespace VehicleService.Application.Tests;

public sealed class CreateSupplierCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesSupplierAndSaves()
    {
        var repo = new Mock<ISupplierRepository>();
        var uow = new Mock<IUnitOfWork>();
        Supplier? saved = null;

        repo.Setup(r => r.AddAsync(It.IsAny<Supplier>(), It.IsAny<CancellationToken>()))
            .Callback<Supplier, CancellationToken>((s, _) => saved = s)
            .Returns(Task.CompletedTask);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new SupplierCommandHandlers(repo.Object, uow.Object);
        var id = await handler.Handle(
            new CreateSupplierCommand("ACME Transport", "C-001", 1.05m),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, id);
        Assert.NotNull(saved);
        Assert.Equal("ACME Transport", saved!.Name);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
