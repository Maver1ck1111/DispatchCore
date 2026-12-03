using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests;

public class ResourceTest
{
    public static TheoryData<Result<Resource>> InvalidResorcesInputs => new()
    {
        { Resource.Create("test", ResourceType.Human, Guid.Empty) },
        { Resource.Create(string.Empty, ResourceType.Human, Guid.NewGuid()) }
    };
    
    [Theory]
    [MemberData(nameof(InvalidResorcesInputs))]
    public void CreateResourceWithSingleErrors(Result<Resource> result)
    {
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
