using Domain.Enums;

namespace Domain.Tests;

public class OrganisationTest
{
    public static TheoryData<Result<Organisation>> InvalidOrganisationsInputs => new()
    {
        { Organisation.Create(string.Empty, "test", Status.Active) },
        { Organisation.Create("test", string.Empty, Status.Active) }
    };
    
    [Theory]
    [MemberData(nameof(InvalidOrganisationsInputs))]
    public void CreateOrganisationWithSingleErrors(Result result)
    {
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
