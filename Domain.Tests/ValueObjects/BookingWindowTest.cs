using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests.ValueObjects;

public class BookingWindowTest
{
    public static TheoryData<TimeSpan, TimeSpan> IncorrectBookingWindowValues = new()
    {
        {new TimeSpan(-10, 0, 0), new TimeSpan(10,0,0)},
        {new TimeSpan(100, 0, 0), new TimeSpan(10,0,0)},
    };

    [Theory]
    [MemberData(nameof(IncorrectBookingWindowValues))]
    public void CheckBookingWindowCreation_ShouldReturnValidationErrors(TimeSpan min, TimeSpan max)
    {
        var result = BookingWindow.Create(min, max);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }

    [Fact]
    public void CheckBookingWindowCreationWithTwoIncorrectValue()
    {
        var result = BookingWindow.Create(new TimeSpan(10, 0, 0), new TimeSpan(-10, 0, 0));
        CommonTests.CheckMiltpleErrors(result, 2, ErrorType.Validation);
    }

    [Fact]
    public void CheckBookingWindowCreation_ShouldSuccess()
    {
        var result = BookingWindow.Create(
            new TimeSpan(1, 0, 0), new TimeSpan(30, 0, 0, 0));
        CommonTests.CheckSuccess(result);
    }
}
