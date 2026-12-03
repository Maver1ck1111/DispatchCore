using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests;

public class NonWorkingDateTimeTest
{
    [Fact]
    public void CreateNonWorkingHoursWithStartDateBiggerThanEnd_ShouldReturnValidationError()
    {
        var result = NonWorkingDayTime.Create(new DateTime(2026, 12, 10), new DateTime(2026, 11, 10));

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateWorkingHours_ShouldReturnSuccess()
    {
        var result = NonWorkingDayTime.Create(new DateTime(2026, 10, 10), new DateTime(2026, 11, 10));

        CommonTests.CheckSuccess(result);
    }
}
