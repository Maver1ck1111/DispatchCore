using Domain.Enums;

namespace Domain.Tests;

public class BranchTest
{
    
    [Fact]
    public void CreateBranchWithEmptyName_ShouldReturnValidationError()
    {
        var result = Branch.Create(string.Empty, "test", Status.Active, Guid.NewGuid());

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBranchWithEmptySlug_ShouldReturnValidationError()
    {
        var result = Branch.Create("test", string.Empty, Status.Active, Guid.NewGuid());
        
        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBranchWithEmptyOrganisationId_ShouldReturnValidationError()
    {
        var result = Branch.Create("test", "test", Status.Active, Guid.Empty);
        
        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBranchWithAllEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Branch.Create(string.Empty, string.Empty, Status.Active, Guid.Empty);

        CommonTests.CheckMiltpleValidationErrors(result, 3);
    }
    
    [Fact]
    public void CreateBranch_ShouldReturnSuccess()
    {
        var result = Branch.Create("test", "test", Status.Active, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
