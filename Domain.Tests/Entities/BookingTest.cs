using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests.Entities;

public class BookingTest
{
    public static TheoryData<Result<Booking>> InvalidBookingInputs => new()
    {
        { Booking.Create(Guid.Empty, Guid.NewGuid(), DateTime.MaxValue, null) },
        { Booking.Create(Guid.NewGuid(), Guid.Empty, DateTime.MaxValue, null) },
        { Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), null)},
        { Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.Empty) }
    };
    
    [Theory]
    [MemberData(nameof(InvalidBookingInputs))]
    public void CreateBookingWithSingleValidationErrors(Result<Booking> result)
    {
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBooking_ShouldReturnSuccess()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
