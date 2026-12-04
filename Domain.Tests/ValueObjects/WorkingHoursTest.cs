using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests.ValueObjects;

public class WorkingHoursTest
{
    [Fact]
    public void CreateWorkingHoursWithEndDateBiggerThanStart_ShouldReturnValidationError()
    {
        var result = WorkingSchedule.Create(DayOfWeek.Friday, new TimeOnly(20, 30), new TimeOnly(10, 30));

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateWorkingHours_ShouldReturnSuccess()
    {
        var result = WorkingSchedule.Create(DayOfWeek.Friday, new TimeOnly(10, 30), new TimeOnly(20, 30));

        CommonTests.CheckSuccess(result);
    }
}
