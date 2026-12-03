using Domain.ValueObjects;

namespace Domain.Entities;

public class Service : BaseEntity
{
    private string _name;
    private Money _cost;
    private double _time;
    private Guid _resourceId;
    
    private Service(
        Guid id,
        string name,
        Money cost,
        double time,
        Guid resourceId)
    {
        _id = id;
        _name = name;
        _cost = cost;
        _time = time;
        _resourceId = resourceId;
    }

    public static Result<Service> Create(string name, Money cost, double time, Guid resourceId)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(resourceId, nameof(resourceId))
            .Ensure(time > 0, "Time cannot be less than zero")
            .ToResult(() => new Service(Guid.NewGuid(), name, cost, time, resourceId));
    }
}
