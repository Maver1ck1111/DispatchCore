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

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateResourceWithEmptyBranchId_ShouldReturnValidationError()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.Empty);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateResourceWithEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Resource.Create(string.Empty, ResourceType.Human, Guid.Empty);

        CommonTests.CheckMiltpleValidationErrors(result, 2);
    }
    
    [Fact]
    public void CreateResource_ShouldReturnSuccess()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
