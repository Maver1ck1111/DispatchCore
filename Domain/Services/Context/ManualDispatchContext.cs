using Domain.Entities;

namespace Domain.Services.Context;

public record DispatchContext(Branch Branch, IReadOnlyList<Resource> Resources, Service Service, DateTime When);
