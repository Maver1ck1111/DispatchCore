using Domain.Entities;

namespace Domain.Services;

public static class AvailabilityService
{
    public static bool IsAvailable(IReadOnlyList<Booking> booking, Guid resorceId, DateTime when, TimeSpan duration)
    {
        return !booking.Any(b =>
            b.GetResorceId() == resorceId &&
            b.IsActive() &&
            b.OverlapsWith(when, duration));
    }
}
