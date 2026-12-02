using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests;

public class NonWorkingDateTimeTest
{
    [Fact]
    public void CreateNonWorkingHoursWithEndDateBiggerThanStart_ShouldReturnValidationError()
    {
        var result = NonWorkingDayTime.Create(new DateTime(2026, 12, 10), new DateTime(2026, 11, 10));

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateWorkingHours_ShouldReturnSuccess()
    {
        var result = NonWorkingDayTime.Create(new DateTime(2026, 10, 10), new DateTime(2026, 11, 10));

        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
}
