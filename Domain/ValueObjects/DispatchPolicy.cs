using Domain.Enums;

namespace Domain.ValueObjects;

public record DispatchPolicy
{
    public DispatchType DispatchType { get; }
    public StrategyType? StrategyType { get; }
    private DispatchPolicy(DispatchType dispatchType, StrategyType? strategyType = null)
    {
        DispatchType = dispatchType;
        StrategyType = strategyType;
    }

    public static DispatchPolicy AutoAssign(StrategyType strategyType) => new DispatchPolicy(DispatchType.AutoAssign, strategyType);
    public static DispatchPolicy Manual() => new DispatchPolicy(DispatchType.Manual);
    public static DispatchPolicy ExplicitOnly() => new DispatchPolicy(DispatchType.Explicit);
};
