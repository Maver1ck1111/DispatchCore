using Domain.Entities;

namespace Domain.Services.Context;

public record StrategyDispatchContext(
    IReadOnlyList<Resource> Resources,
    IReadOnlyList<Booking> ExictingBookings,
    Branch Branch,
    Service Service,
    DateTime When,
    TimeSpan Duration);
