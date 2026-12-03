using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests;

public class BranchTest
{
    private static Branch CreateCorrectBranchWithWorkingDays()
    {
        var branch = Branch.Create("test", "test", Status.Active, Guid.NewGuid()).Value!;
        branch.AddWorkingHours(WorkingHours.Create(DayOfWeek.Monday, new TimeOnly(10, 30), new TimeOnly(13, 30)).Value!);
        return branch;
    }

    private static WorkingHours CreateCorrectWorkingHours(TimeOnly startTime, TimeOnly endTime) => WorkingHours.Create(DayOfWeek.Monday, startTime, endTime).Value!;

    public static TheoryData<Result<Branch>> InvalidBranchInputs => new()
    {
        { Branch.Create(string.Empty, "test", Status.Active, Guid.NewGuid()) },
        { Branch.Create("test", string.Empty, Status.Active, Guid.NewGuid()) },
        { Branch.Create("test", "test", Status.Active, Guid.Empty) }
    };

    public static TheoryData<Result> InvalidWorkingHoursInputs => new()
    {
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(12, 30)))
        }, // Working Day With Left Overlap
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(11, 30), new TimeOnly(14, 30)))
        }, // Working Day With Right Over lap
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(11, 30), new TimeOnly(12, 30)))
        }, // Working Day Inside Anoter Record
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(14, 30)))
        }, // Working Day On Top Anoter Record
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)))
        } // Same Working Day
    };

    public static TheoryData<Result> CorrectWorkingHoursInputs => new()
     {
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(10, 30)))
        }, // Working Day With Same Value On Start And End Dates
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(13, 30), new TimeOnly(14, 30)))
        }, // Working Day With Same Value On End And Start Dates
        {
            CreateCorrectBranchWithWorkingDays()
                .AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(0, 30), new TimeOnly(2, 30)))
        } // Just Correct Working Day
     };

    //Branch Creation
    [Theory]
    [MemberData(nameof(InvalidBranchInputs))]
    public void CreateBranchWithSingleValidationError(Result<Branch> result)
    {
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
    public void AddWorkingDayWithOverlaps(Result result)
    {
        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }

    [Theory]
    [MemberData(nameof(CorrectWorkingHoursInputs))]
    public void AddWorkingDay_ShouldReturnSuccess(Result result)
    {
        CommonTests.CheckSuccess(result);
    }
}
