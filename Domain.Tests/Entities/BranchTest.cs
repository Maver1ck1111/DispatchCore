using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests.Entities;

public class BranchTest
{
    public static TheoryData<string, string, Status, Guid> InvalidBranchInputs => new()
    {
        { string.Empty, "test", Status.Active, Guid.NewGuid() },
        { "test", string.Empty, Status.Active, Guid.NewGuid() },
        { "test", "test", Status.Active, Guid.Empty }
    };

    public static TheoryData<Branch, WorkingSchedule> InvalidWorkingHoursInputs => new()
    {
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(9, 30), endTime:new TimeOnly(12, 30))
        }, // Working Day With Left Overlap
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(11, 30), endTime: new TimeOnly(14, 30))
        }, // Working Day With Right Over lap
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(11, 30), endTime: new TimeOnly(12, 30))
        }, // Working Day Inside Anoter Record
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(9, 30), endTime: new TimeOnly(14, 30))
        }, // Working Day On Top Anoter Record
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(10, 30), endTime: new TimeOnly(13, 30))
        } // Same Working Day
    };

    // checking the touching time
    public static TheoryData<Branch, WorkingSchedule> CorrectWorkingHoursInputs => new()
     {
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(9, 30), endTime: new TimeOnly(10, 30))
        },
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(13, 30), endTime: new TimeOnly(14, 30))
        },
        {
            CommonFactory.CreateBranchWithSchedule(),
            CommonFactory.CreateWorkingHours(startTime: new TimeOnly(0, 30), endTime: new TimeOnly(2, 30))
        } // just correct value
     };

    //Branch Creation
    [Theory]
    [MemberData(nameof(InvalidBranchInputs))]
    public void CreateBranchWithSingleValidationError(string name, string slug, Status status, Guid organisationId)
    {
        var result = Branch.Create(name, slug, status, organisationId);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }

    [Fact]
    public void CreateBranchWithAllEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Branch.Create(string.Empty, string.Empty, Status.Active, Guid.Empty);

        CommonTests.CheckMiltpleErrors(result, 3, ErrorType.Validation);
    }

    [Fact]
    public void CreateBranch_ShouldReturnSuccess()
    {
        var result = Branch.Create("test", "test", Status.Active, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }

    // Add Working Days
    [Theory]
    [MemberData(nameof(InvalidWorkingHoursInputs))]
    public void AddWorkingDayWithOverlaps(Branch branch, WorkingSchedule workingHours)
    {
        var result = branch.AddWorkingHours(workingHours);
        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }

    [Theory]
    [MemberData(nameof(CorrectWorkingHoursInputs))]
    public void AddWorkingDay_ShouldReturnSuccess(Branch branch, WorkingSchedule workingHours)
    {
        var result = branch.AddWorkingHours(workingHours);
        CommonTests.CheckSuccess(result);
    }

    //Is open during
    public static TheoryData<Branch, DateTime, TimeSpan> IncorrectDates => new()
    {
        {
            CommonFactory.CreateBranchWithSchedule(),
            new DateTime(new DateOnly(2038, 1, 4), new TimeOnly(9, 30)),
            new TimeSpan(2,0,0)
        }, //left overlap
        {
            CommonFactory.CreateBranchWithSchedule(),
            new DateTime(new DateOnly(2038, 1, 4), new TimeOnly(14, 30)),
            new TimeSpan(2,0,0)
        }, //right overlap
        {
            CommonFactory.CreateBranchWithSchedule(),
            new DateTime(new DateOnly(2038, 1, 4), new TimeOnly(8, 30)),
            new TimeSpan(10,0,0)
        } // Over all schedule
    };

    [Theory]
    [MemberData(nameof(IncorrectDates))]
    public void CheckIsWorkingDuring_ShouldReturnFalse(Branch branch, DateTime date, TimeSpan duratiion)
    {
        var result = branch.IsOpenDuring(date, duratiion);

        result.Should().BeFalse();
    }

    [Fact]
    public void CheckIsWorkingDuring_ShouldReturnTrue()
    {
        var branch = CommonFactory.CreateBranchWithSchedule();

        var result = branch.IsOpenDuring(
            new DateTime(new DateOnly(2038, 1, 4), new TimeOnly(11, 30)), 
            new TimeSpan(0, 30, 0));

        result.Should().BeTrue();
    }
}
