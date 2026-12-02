using Domain.Enums;

using FluentAssertions;

namespace Domain.Tests;

public class OrganisationTest
{
    [Fact]
    public void CreateOrganisationWithEmptyName_ShouldReturnValidationError()
    {
        var result = Organisation.Create(string.Empty, "test", Status.Active);

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateOrganisationWithEmptySlug_ShouldReturnValidationError()
    {
        var result = Organisation.Create("test", string.Empty, Status.Active);

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateOrganisationWithEmptyValues_ShouldReturnValidationError()
    {
        var result = Organisation.Create(string.Empty, string.Empty, Status.Active);

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(2);
        
        foreach (var error in result.Errors)
        {
            error.Type.Should().Be(ErrorType.Validation);
        }
    }
    
    [Fact]
    public void CreateOrganisation_ShouldReturnSuccess()
    {
        var result = Organisation.Create("test", "test", Status.Active);

        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
}
