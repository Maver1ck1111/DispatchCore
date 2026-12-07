using Domain.Entities;

namespace Domain.Services.Context;

public record ManualDispatchContext(Branch Branch, IReadOnlyList<Resource> Resources, Service Service, DateTime When);
