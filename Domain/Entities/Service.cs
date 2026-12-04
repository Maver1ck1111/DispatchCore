using Domain.ValueObjects;

namespace Domain.Entities;

public class Service : BaseEntity
{
    private string _name;
    private Money _cost;
    private TimeSpan _duration;
    private Guid _branchId;
    
    private Service(
        Guid id,
        string name,
        Money cost,
        TimeSpan duration,
        Guid branchId)
    {
        Id = id;
        _name = name;
        _cost = cost;
        _duration = duration;
        _branchId = branchId;
    }

    public static Result<Service> Create(string name, Money cost, TimeSpan duration, Guid branchId)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(branchId, nameof(branchId))
            .Ensure(duration > TimeSpan.Zero, "Time cannot be less than zero")
            .ToResult(() => new Service(Guid.NewGuid(), name, cost, duration, branchId));
    }

    public TimeSpan GetDuration() => _duration;

    public bool IsReleatedToBranch(Guid branchId) => branchId == _branchId;
}
