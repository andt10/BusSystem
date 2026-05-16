using BookingService.Application.Bookings.CreateBooking;
using BookingService.Domain;
using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Events;
using MassTransit;
using Moq;

namespace BookingService.Tests;

public sealed class CreateBookingCommandHandlerTests
{
    [Fact]
    public async Task Handle_CreatesBookingAndPublishesEvent()
    {
        var repo = new Mock<IBookingRepository>();
        var uow = new Mock<IBookingUnitOfWork>();
        var publish = new Mock<IPublishEndpoint>();
        Booking? savedBooking = null;

        repo.Setup(r => r.AddRequestAsync(It.IsAny<BookingRequest>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        repo.Setup(r => r.AddBookingAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()))
            .Callback<Booking, CancellationToken>((b, _) => savedBooking = b)
            .Returns(Task.CompletedTask);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new CreateBookingCommandHandler(repo.Object, uow.Object, publish.Object);
        var userId = Guid.NewGuid();

        var id = await handler.Handle(
            new CreateBookingCommand(
                userId,
                Guid.NewGuid(),
                VehicleType.MiniBus,
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                2,
                [new PassengerInput("Alice", "0901"), new PassengerInput("Bob", null)]),
            CancellationToken.None);

        Assert.NotNull(savedBooking);
        Assert.Equal(id, savedBooking!.Id);
        Assert.Equal(2, savedBooking.Passengers.Count);
        publish.Verify(
            p => p.Publish(It.IsAny<BookingCreatedIntegrationEvent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
