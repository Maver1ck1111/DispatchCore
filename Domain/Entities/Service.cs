using Domain.ValueObjects;

namespace Domain.Entities;

public class Service : BaseEntity
{
    private string _name;
    private Money _cost;
    private TimeSpan _time;
    private Guid _branchId;
    
    private Service(
        Guid id,
        string name,
        Money cost,
        TimeSpan time,
        Guid branchId)
    {
        _id = id;
        _name = name;
        _cost = cost;
        _time = time;
        _branchId = branchId;
    }

    public static Result<Service> Create(string name, Money cost, TimeSpan time, Guid branchId)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(branchId, nameof(branchId))
            .Ensure(time > TimeSpan.Zero, "Time cannot be less than zero")
            .ToResult(() => new Service(Guid.NewGuid(), name, cost, time, branchId));
    }
}
