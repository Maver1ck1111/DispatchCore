using Domain.Entities;

namespace Domain.Services.DispatchStrategies;

public record DispatchStrategyContext(
    IReadOnlyList<Resource> AvailableResources,
    IReadOnlyList<Booking> ExistingBookings,
    DateTime When,
    TimeSpan Duration,
    Branch? Branch = null);
