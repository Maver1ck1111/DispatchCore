using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests.Entities;

public class BranchTest
{
    private static Branch CreateCorrectBranchWithWorkingDays()
    {
        var branch = Branch.Create("test", "test", Status.Active, Guid.NewGuid()).Value!;
        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        return branch;
    }

    private static WorkingHours CreateCorrectWorkingHours(TimeOnly startTime, TimeOnly endTime) => WorkingHours.Create(DayOfWeek.Monday, startTime, endTime).Value!;

    public static TheoryData<string, string, Status, Guid> InvalidBranchInputs => new()
    {
        { string.Empty, "test", Status.Active, Guid.NewGuid() },
        { "test", string.Empty, Status.Active, Guid.NewGuid() },
        { "test", "test", Status.Active, Guid.Empty }
    };

    public static TheoryData<Branch, WorkingHours> InvalidWorkingHoursInputs => new()
    {
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(12, 30))
        }, // Working Day With Left Overlap
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(11, 30), new TimeOnly(14, 30))
        }, // Working Day With Right Over lap
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(11, 30), new TimeOnly(12, 30))
        }, // Working Day Inside Anoter Record
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(14, 30))
        }, // Working Day On Top Anoter Record
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30))
        } // Same Working Day
    };

    // checking the touching time
    public static TheoryData<Branch, WorkingHours> CorrectWorkingHoursInputs => new()
     {
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(10, 30))
        },
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(13, 30), new TimeOnly(14, 30))
        },
        {
            CreateCorrectBranchWithWorkingDays(),
            CreateCorrectWorkingHours(new TimeOnly(0, 30), new TimeOnly(2, 30))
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
    public void AddWorkingDayWithOverlaps(Branch branch, WorkingHours workingHours)
    {
        var result = branch.AddWorkingHours(workingHours);
        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }

    [Theory]
    [MemberData(nameof(CorrectWorkingHoursInputs))]
    public void AddWorkingDay_ShouldReturnSuccess(Branch branch, WorkingHours workingHours)
    {
        var result = branch.AddWorkingHours(workingHours);
        CommonTests.CheckSuccess(result);
    }
}
