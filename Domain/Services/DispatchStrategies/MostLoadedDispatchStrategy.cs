using Domain.Entities;
using Domain.Services.Strategies;

namespace Domain.Services.DispatchStrategies;

public class MostLoadedDispatchStrategy : IDispatchStrategy
{
    public Resource? SelectResource(DispatchStrategyContext context)
    {
        var availableResources = context.AvailableResources;
        var existingBookings = context.ExistingBookings;
        var when = context.When;

        List<(Resource, int)> bokkingCountForResource = new();

        foreach (var resource in availableResources)
        {
            var bookingCount = existingBookings.Count(x =>
                x.GetResorceId() == resource.Id
                && x.IsActive() && when.Date == x.GetDateTime().Date);

            bokkingCountForResource.Add((resource, bookingCount));
        }

        return bokkingCountForResource.OrderByDescending(x => x.Item2).FirstOrDefault().Item1;
    }
}
