using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests.Entities;

public class BookingTest
{
    public static TheoryData<Guid, Guid, DateTime, Guid?> InvalidBookingInputs => new()
    {
        { Guid.Empty, Guid.NewGuid(), DateTime.MaxValue, null },
        { Guid.NewGuid(), Guid.Empty, DateTime.MaxValue, null },
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), null },
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.Empty}
    };
    
    [Theory]
    [MemberData(nameof(InvalidBookingInputs))]
    public void CreateBookingWithSingleValidationErrors(Guid branchId, Guid serviceId, DateTime dateTime, Guid? resourceId)
    {
        var result = Booking.Create(branchId, serviceId, dateTime, resourceId);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBooking_ShouldReturnSuccess()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
