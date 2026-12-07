using Domain.Entities;
using Domain.Services.Strategies;

namespace Domain.Services.DispatchStrategies;

public class MinimalGapDispatchStrategy : IDispatchStrategy
{
    public Resource? SelectResource(DispatchStrategyContext context)
    {
        var availableResources = context.AvailableResources;
        var existingBookings = context.ExistingBookings;
        var when = context.When;
        var duration = context.Duration;

        List<(Resource, TimeSpan)> minimalGapForResource = new();

        foreach (var resource in availableResources)
        {
            var bookingsForResource = existingBookings
                .Where(x => x.IsActive()
                    && x.GetResorceId() == resource.Id
                    && when.Date == x.GetDateTime().Date);

            var newEnd = when + duration;
            var min = TimeSpan.MaxValue;

            foreach (var booking in bookingsForResource)
            {
                var bookingStart = booking.GetDateTime();
                var bookingEnd = bookingStart + booking.GetDuration();
                TimeSpan gap;

                if (bookingEnd <= when)
                    gap = when - bookingEnd;
                else if (bookingStart >= newEnd)
                    gap = bookingStart - newEnd;
                else
                    continue;

                if (gap < min)
                    min = gap;
            }

            minimalGapForResource.Add((resource, min));
        }

        return minimalGapForResource.OrderBy(x => x.Item2).FirstOrDefault().Item1;
    }
}
