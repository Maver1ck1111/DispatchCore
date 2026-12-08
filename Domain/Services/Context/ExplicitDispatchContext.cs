using Domain.Entities;

namespace Domain.Services.Context;

public record ExplicitDispatchContext(Branch Branch, Service Service, IReadOnlyList<Booking> ExictingBookings, Resource Resource, DateTime When);

