using Domain.Entities;
using Domain.Services.Strategies;

namespace Domain.Services.DispatchStrategies;

public class MostLoadedDispatchStrategy : IDispatchStrategy
{
    public Resource? SelectResource(
        IReadOnlyList<Resource> availableResources,
        IReadOnlyList<Booking> existingBookings,
        DateTime when, TimeSpan duration)
    {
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
