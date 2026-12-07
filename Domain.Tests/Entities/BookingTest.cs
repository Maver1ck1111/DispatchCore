using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests.Entities;

public class BookingTest
{
    public static TheoryData<Guid, Guid, DateTime, Guid?, TimeSpan> InvalidBookingInputs => new()
    {
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, null, new TimeSpan(-10, -10, 0) },
        { Guid.Empty, Guid.NewGuid(), DateTime.MaxValue, null, new TimeSpan(10, 10, 0) },
        { Guid.NewGuid(), Guid.Empty, DateTime.MaxValue, null, new TimeSpan(10, 10, 0)  },
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), null, new TimeSpan(10, 10, 0)  },
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.Empty, new TimeSpan(10, 10, 0) }
    };

    [Theory]
    [MemberData(nameof(InvalidBookingInputs))]
    public void CreateBookingWithSingleValidationErrors(Guid branchId, Guid serviceId, DateTime dateTime, Guid? resourceId, TimeSpan duration)
    {
        var result = Booking.Create(branchId, serviceId, dateTime, duration, resourceId);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }

    [Fact]
    public void CreateBooking_ShouldReturnSuccess()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, new TimeSpan(10, 10, 0), Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
