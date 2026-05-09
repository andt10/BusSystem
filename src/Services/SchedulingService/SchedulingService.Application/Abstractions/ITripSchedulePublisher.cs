namespace SchedulingService.Application.Abstractions;

public interface ITripSchedulePublisher
{
    Task PublishStubTripAsync();
}
