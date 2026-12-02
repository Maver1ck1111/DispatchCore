using Domain.Enums;

using FluentAssertions;

namespace Domain.Tests;

public class BranchTest
{
    
    [Fact]
    public void CreateBranchWithEmptyName_ShouldReturnValidationError()
    {
        var result = Branch.Create(string.Empty, "test", Status.Active, Guid.NewGuid());
        
        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBranchWithEmptySlug_ShouldReturnValidationError()
    {
        var result = Branch.Create("test", string.Empty, Status.Active, Guid.NewGuid());
        
        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBranchWithEmptyOrganisationId_ShouldReturnValidationError()
    {
        var result = Branch.Create("test", "test", Status.Active, Guid.Empty);
        
        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateBranchWithAllEmptyValues_ShouldReturnValidationError()
    {
        var result = Branch.Create(string.Empty, string.Empty, Status.Active, Guid.Empty);
        
        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(3);
        
        foreach (var error in result.Errors)
        {
            error.Type.Should().Be(ErrorType.Validation);
        }
    }
    
    [Fact]
    public void CreateBranch_ShouldReturnSuccess()
    {
        var result = Branch.Create("test", "test", Status.Active, Guid.NewGuid());
        
        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
}
