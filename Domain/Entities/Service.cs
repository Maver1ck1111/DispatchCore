using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Service : BaseEntity
{
    private string _name;
    private Money _cost;
    private TimeSpan _duration;
    private Guid _branchId;
    private DispatchPolicy _dispatchPolicy;
    private bool _allowMultiDay;

    private Service(
        Guid id,
        string name,
        Money cost,
        TimeSpan duration,
        Guid branchId,
        DispatchPolicy dispatchPolicy,
        bool allowMultiDay)
    {
        Id = id;
        _name = name;
        _cost = cost;
        _duration = duration;
        _branchId = branchId;
        _dispatchPolicy = dispatchPolicy;
        _allowMultiDay = allowMultiDay;
    }

    public static Result<Service> Create(
        string name, Money cost,
        TimeSpan duration, Guid branchId,
        DispatchPolicy dispatchType, bool allowMultiDay)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(branchId, nameof(branchId))
            .Ensure(duration > TimeSpan.Zero, "Time cannot be less than zero")
            .ToResult(() => new Service(Guid.NewGuid(), name, cost, duration, branchId, dispatchType, allowMultiDay));
    }

    public TimeSpan GetDuration() => _duration;

    public bool IsReleatedToBranch(Guid branchId) => branchId == _branchId;

    public bool IsAllowMultiDay() => _allowMultiDay;

    public DispatchType GetDispatchType() => _dispatchPolicy.DispatchType;
    public StrategyType? GetStrategyType() => _dispatchPolicy.StrategyType;
}
