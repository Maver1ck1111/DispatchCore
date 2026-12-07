using Domain.Entities;

namespace Domain.Services.Strategies;

public interface IDispatchStrategy
{
    Resource? SelectResource(
        IReadOnlyList<Resource> availableResources,
        IReadOnlyList<Booking> existingBookings,
        DateTime when,
        TimeSpan duration);
}
