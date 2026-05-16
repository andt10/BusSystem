using BookingService.Application.Abstractions;
using BookingService.Application.Bookings.ConfirmBooking;
using BookingService.Domain;
using BookingService.Domain.Bookings;
using Bus.BuildingBlocks.Contracts.Enums;
using Bus.BuildingBlocks.Contracts.Events;
using Bus.BuildingBlocks.Contracts.Internal;
using MassTransit;
using Moq;

namespace BookingService.Tests;

public sealed class ConfirmBookingCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenAvailable_ConfirmsAndPublishesEvent()
    {
        var booking = CreatePendingBooking();
        var repo = new Mock<IBookingRepository>();
        var uow = new Mock<IBookingUnitOfWork>();
        var vehicleClient = new Mock<IVehicleAvailabilityClient>();
        var audit = new Mock<IAuditLogger>();
        var publish = new Mock<IPublishEndpoint>();

        repo.Setup(r => r.GetBookingAsync(booking.Id, It.IsAny<CancellationToken>())).ReturnsAsync(booking);
        repo.Setup(r => r.GetRequestAsync(booking.BookingRequestId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(BookingRequest.Create(booking.UserId, booking.RouteId, booking.RequestedVehicleType, booking.TravelDate, booking.PassengerCount));
        repo.Setup(r => r.IsVehicleBookedAsync(It.IsAny<Guid>(), booking.TravelDate, booking.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        vehicleClient.Setup(v => v.CheckAvailabilityAsync(It.IsAny<Guid>(), booking.TravelDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VehicleAvailabilityDto(Guid.NewGuid(), booking.TravelDate, true, null));
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var vehicleId = Guid.NewGuid();
        var handler = new ConfirmBookingCommandHandler(repo.Object, uow.Object, vehicleClient.Object, audit.Object, publish.Object);
        var ok = await handler.Handle(new ConfirmBookingCommand(booking.Id, vehicleId, null, null, 1_500_000m), CancellationToken.None);

        Assert.True(ok);
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        publish.Verify(p => p.Publish(It.IsAny<BookingConfirmedIntegrationEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenVehicleUnavailable_Throws()
    {
        var booking = CreatePendingBooking();
        var repo = new Mock<IBookingRepository>();
        repo.Setup(r => r.GetBookingAsync(booking.Id, It.IsAny<CancellationToken>())).ReturnsAsync(booking);
        var vehicleClient = new Mock<IVehicleAvailabilityClient>();
        vehicleClient.Setup(v => v.CheckAvailabilityAsync(It.IsAny<Guid>(), booking.TravelDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VehicleAvailabilityDto(Guid.NewGuid(), booking.TravelDate, false, "Maintenance"));

        var handler = new ConfirmBookingCommandHandler(
            repo.Object,
            Mock.Of<IBookingUnitOfWork>(),
            vehicleClient.Object,
            Mock.Of<IAuditLogger>(),
            Mock.Of<IPublishEndpoint>());

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new ConfirmBookingCommand(booking.Id, Guid.NewGuid(), null, null, 0), CancellationToken.None));
    }

    private static Booking CreatePendingBooking()
    {
        var request = BookingRequest.Create(Guid.NewGuid(), Guid.NewGuid(), VehicleType.StandardBus, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)), 1);
        return Booking.CreateFromRequest(request, [("Passenger", null)]);
    }
}
