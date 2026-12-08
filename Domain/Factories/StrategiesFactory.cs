using Domain.Enums;
using Domain.Services.DispatchStrategies;
using Domain.Services.Strategies;

namespace Domain.Factories;

public static class StrategiesFactory
{
    public static IDispatchStrategy CreateStrategy(StrategyType strategyType) =>
        strategyType switch
        {
            StrategyType.LeastLoaded => new LeastLoadedDispatchStrategy(),
            StrategyType.MinimalGap => new MinimalGapDispatchStrategy(),
            StrategyType.MostLoaded => new MostLoadedDispatchStrategy(),
            _ => throw new ArgumentOutOfRangeException(nameof(strategyType), strategyType, "Unknown strategy type")
        };
}
