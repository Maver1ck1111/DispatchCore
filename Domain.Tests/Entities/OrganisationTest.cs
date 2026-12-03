using Domain.Enums;

namespace Domain.Tests;

public class OrganisationTest
{
    [Fact]
    public void CreateOrganisationWithEmptyName_ShouldReturnValidationError()
    {
        var result = Organisation.Create(string.Empty, "test", Status.Active);

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateOrganisationWithEmptySlug_ShouldReturnValidationError()
    {
        var result = Organisation.Create("test", string.Empty, Status.Active);

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateOrganisationWithEmptyValues_ShouldReturnValidationErrors()
    {
        var result = Organisation.Create(string.Empty, string.Empty, Status.Active);

        CommonTests.CheckMiltpleErrors(result, 2, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateOrganisation_ShouldReturnSuccess()
    {
        var result = Organisation.Create("test", "test", Status.Active);

        CommonTests.CheckSuccess(result);
    }
}
