using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests.Entities;

public class OrganisationTest
{
    public static TheoryData<string, string, Status> InvalidOrganisationsInputs => new()
    {
        { string.Empty, "test", Status.Active },
        { "test", string.Empty, Status.Active }
    };

    [Theory]
    [MemberData(nameof(InvalidOrganisationsInputs))]
    public void CreateOrganisationWithSingleErrors(string name, string slug, Status status)
    {
        var result = Organisation.Create(name, slug, status);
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
