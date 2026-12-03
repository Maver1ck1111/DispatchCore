using Domain.ValueObjects;

namespace Domain.Entities;

public class Service : BaseEntity
{
    private string _name;
    private Money _cost;
    private TimeSpan _time;
    
    private Service(
        Guid id,
        string name,
        Money cost,
        TimeSpan time)
    {
        _id = id;
        _name = name;
        _cost = cost;
        _time = time;
    }

    public static Result<Service> Create(string name, Money cost, TimeSpan time)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .Ensure(time.Minutes > 0, "Time cannot be less than zero")
            .ToResult(() => new Service(Guid.NewGuid(), name, cost, time));
    }
}
