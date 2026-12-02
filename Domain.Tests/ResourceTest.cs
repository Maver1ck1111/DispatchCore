using Domain.Entities;
using Domain.Enums;

using FluentAssertions;

namespace Domain.Tests;

public class ResourceTest
{
    [Fact]
    public void CreateResourceWithEmptyName_ShouldReturnValidationError()
    {
        var result = Resource.Create(string.Empty, ResourceType.Human, Guid.NewGuid());

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResourceWithEmptyBranchId_ShouldReturnValidationError()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.Empty);

        result.IsFailure.Should().Be(true);
        result.Errors.Should().HaveCount(1);
        result.Errors[0].Type.Should().Be(ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResource_ShouldReturnSuccess()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.NewGuid());

        result.IsSuccess.Should().Be(true);
        result.Value.Should().NotBeNull();
    }
}
