using Domain.Entities;
using Domain.Services.DispatchStrategies;

namespace Domain.Services.Strategies;

public interface IDispatchStrategy
{
    Resource? SelectResource(DispatchStrategyContext context);
}
