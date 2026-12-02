using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests;

public class WorkingHoursTest
{
    [Fact]
    public void CreateWorkingHoursWithEndDateBiggerThanStart_ShouldReturnValidationError()
    {
        var result = WorkingHours.Create(DayOfWeek.Friday, new TimeOnly(20, 30), new TimeOnly(10, 30));

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateWorkingHours_ShouldReturnSuccess()
    {
        var result = WorkingHours.Create(DayOfWeek.Friday, new TimeOnly(10, 30), new TimeOnly(20, 30));

        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
}
