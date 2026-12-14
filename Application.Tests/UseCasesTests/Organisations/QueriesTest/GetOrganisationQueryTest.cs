using Application.Interfaces;
using Application.UseCases.Organisations.Queries;

using Domain.Enums;
using Domain.Tests;

using FluentAssertions;

using Moq;

namespace Application.Tests.UseCasesTests.Organisations.QueriesTest;

public class GetOrganisationQueryTest
{
    private readonly Mock<IOrganisationRepository> _repository;
    public GetOrganisationQueryTest()
    {
        _repository = new Mock<IOrganisationRepository>();
    }

    [Fact]
    public async Task GetOrganisation_ShouldReturnSuccess()
    {
        var organisation = CommonFactory.CreateOrganisation();

        _repository
            .Setup(x => x.GetOrganisationByIdAsync(organisation.Id))
            .ReturnsAsync(organisation);

        var handler = new GetOrganisationQueryHandler(_repository.Object);

        var result = await handler.Handle(new GetOrganisationQuery(organisation.Id), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(organisation);
        _repository.Invocations.Count(i => i.Method.Name == nameof(IOrganisationRepository.GetOrganisationByIdAsync)).Should().Be(1);
    }

    [Fact]
    public async Task GetOrganisation_ShouldReturnNotFoundError()
    {
        var organisation = CommonFactory.CreateOrganisation();

        _repository
            .Setup(x => x.GetOrganisationByIdAsync(organisation.Id));

        var handler = new GetOrganisationQueryHandler(_repository.Object);

        var result = await handler.Handle(new GetOrganisationQuery(organisation.Id), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        CommonTests.CheckSingleError(result, ErrorType.NotFound);
        _repository.Invocations.Count(i => i.Method.Name == nameof(IOrganisationRepository.GetOrganisationByIdAsync)).Should().Be(1);
    }
}
