using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests;

public class BranchTest
{
    private Branch CreateCorrectBranch() => Branch.Create("test", "test", Status.Active, Guid.NewGuid()).Value!;
    private WorkingHours CreateCorrectWorkingHours(TimeOnly startTime, TimeOnly endTime) => WorkingHours.Create(DayOfWeek.Monday, startTime, endTime).Value!;
    
    #region Create entity
    [Fact]
    public void CreateBranchWithEmptyName_ShouldReturnValidationError()
    {
        var result = Branch.Create(string.Empty, "test", Status.Active, Guid.NewGuid());

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBranchWithEmptySlug_ShouldReturnValidationError()
    {
        var result = Branch.Create("test", string.Empty, Status.Active, Guid.NewGuid());
        
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBranchWithEmptyOrganisationId_ShouldReturnValidationError()
    {
        var result = Branch.Create("test", "test", Status.Active, Guid.Empty);
        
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
    #endregion

    #region Add working days
    
    [Fact]
    public void AddWorkingDayWithLeftOverlap_ShoudReturnConflictError()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(12, 30)));

        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }
    
    [Fact]
    public void AddWorkingDayWithLeftOverlapWithSameValueOnStartAndEndDates_ShoudSuccess()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(10, 30)));

        CommonTests.CheckSuccess(result);
    }
    
    [Fact]
    public void AddWorkingDayWithRightOverlap_ShoudReturnConflictError()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(11, 30), new TimeOnly(14, 30)));

        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }
    
    [Fact]
    public void AddWorkingDayWithReftOverlapWithSameValueOnEndAndStartDates_ShoudSuccess()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(13, 30), new TimeOnly(14, 30)));

        CommonTests.CheckSuccess(result);
    }

    [Fact]
    public void AddWorkingDayInsideAnoterRecord_ShouldReturnConflictError()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(11, 30), new TimeOnly(12, 30)));

        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }
    
    [Fact]
    public void AddWorkingDayOnTopAnoterRecord_ShouldReturnConflictError()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(9, 30), new TimeOnly(14, 30)));
        
        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }

    [Fact]
    public void AddSameWorkingDay_ShouldReturnConflictError()
    {
        var branch = CreateCorrectBranch();

        branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));
        var result = branch.AddWorkingHours(CreateCorrectWorkingHours(new TimeOnly(10, 30), new TimeOnly(13, 30)));

        CommonTests.CheckSingleError(result, ErrorType.Conflict);
    }
    #endregion
}
