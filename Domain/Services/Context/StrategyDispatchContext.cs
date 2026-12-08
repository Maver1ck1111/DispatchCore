using Domain.Entities;
using Domain.Enums;

namespace Domain.Services.Context;

public record StrategyDispatchContext(
    IReadOnlyList<Resource> Resources,
    IReadOnlyList<Booking> ExictingBookings,
    Branch Branch,
    Service Service,
    StrategyType StrategyType,
    DateTime When,
    TimeSpan Duration);
