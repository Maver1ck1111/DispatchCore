using Domain.Entities;
using Domain.Services.Strategies;

namespace Domain.Services.DispatchStrategies;

public class FastestDispatchStrategy : IDispatchStrategy
{
    public Resource? SelectResource(DispatchStrategyContext context)
    {
        var branch = context.Branch;
        var resources = context.AvailableResources;
        var duration = context.Duration;
        var start = context.When;
        var bookings = context.ExistingBookings;

        List<(Resource, DateTime)> result = new();

        foreach (var resource in resources)
        {
            var endDateTime = CalculateEndDateTime(branch, resource, bookings, duration, start);

            if (endDateTime.IsFailure)
                continue;

            result.Add((resource, endDateTime.Value));
        }

        var selectedResource = result.OrderBy(x => x.Item2).FirstOrDefault();

        return selectedResource == default ? null : selectedResource.Item1;
    }

    private Result<DateTime> CalculateEndDateTime(
        Branch branch, Resource resource, IReadOnlyList<Booking> bookings, TimeSpan duration, DateTime startDateTime)
    {
        var remaining = duration;
        var cursor = startDateTime;
        const int maxDaysToSearch = 365;

        for (int day = 0; day < maxDaysToSearch; day++)
        {
            var dayShifts = branch.GetShiftsByDate(cursor);

            foreach (var shift in dayShifts)
            {
                var shiftStart = cursor.Date + shift.StartTime.ToTimeSpan();
                var shiftEnd = cursor.Date + shift.EndTime.ToTimeSpan();

                if (shiftEnd <= cursor)
                    continue;

                var effectiveStart = cursor > shiftStart ? cursor : shiftStart;

                var blockingBookings = bookings
                    .Where(x => x.IsActive() && x.GetResorceId() == resource.Id)
                    .Select(x => (Start: x.GetDateTime(), End: x.GetDateTime() + x.GetDuration()))
                    .ToList();

                var freeSlots = resource.GetFreeSlots(effectiveStart, shiftEnd, blockingBookings);

                if (freeSlots.Count == 0)
                    continue;

                if (!branch.IsOpenDuring(effectiveStart, shiftEnd - effectiveStart))
                    continue;

                foreach (var slot in freeSlots)
                {
                    var slotDuration = slot.End - slot.Start;

                    if (remaining <= slotDuration)
                        return Result<DateTime>.Success(slot.Start + remaining);

                    remaining -= slotDuration;
                }

                cursor = shiftEnd;
            }

            cursor = cursor.Date.AddDays(1);
        }

        return Result<DateTime>.Failed(Error.Conflict("Cannot calculate end date within allowed range"));
    }
}
