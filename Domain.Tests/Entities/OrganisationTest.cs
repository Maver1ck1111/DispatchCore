using Domain.Enums;

namespace Domain.Tests;

public class OrganisationTest
{
    [Fact]
    public void CreateOrganisationWithEmptyName_ShouldReturnValidationError()
    {
        var result = Organisation.Create(string.Empty, "test", Status.Active);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateOrganisationWithEmptySlug_ShouldReturnValidationError()
    {
        var result = Organisation.Create("test", string.Empty, Status.Active);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateOrganisationWithEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Organisation.Create(string.Empty, string.Empty, Status.Active);

        CommonTests.CheckMiltpleValidationErrors(result, 2);
    }
    
    [Fact]
    public void CreateOrganisation_ShouldReturnSuccess()
    {
        var result = Organisation.Create("test", "test", Status.Active);

        CommonTests.CheckSuccess(result);
    }
}
