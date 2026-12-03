using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests;

public class ResourceTest
{
    [Fact]
    public void CreateResourceWithEmptyName_ShouldReturnValidationError()
    {
        var result = Resource.Create(string.Empty, ResourceType.Human, Guid.NewGuid());

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResourceWithEmptyBranchId_ShouldReturnValidationError()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.Empty);

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResourceWithEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Resource.Create(string.Empty, ResourceType.Human, Guid.Empty);

        CommonTests.CheckMiltpleErrors(result, 2, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateResource_ShouldReturnSuccess()
    {
        var result = Resource.Create("test", ResourceType.Human, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
