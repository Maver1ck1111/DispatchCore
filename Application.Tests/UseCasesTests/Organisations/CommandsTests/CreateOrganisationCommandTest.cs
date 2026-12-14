using Application.Interfaces;
using Application.UseCases.Organisations.Commands;

using Domain.Entities;
using Domain.Enums;
using Domain.Tests;
using Domain.Tests.Entities;

using FluentAssertions;

using Moq;

namespace Application.Tests.UseCasesTests.Organisations.CommandsTests;

public class CreateOrganisationCommandTest
{
    private readonly Mock<IOrganisationRepository> _repository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    public CreateOrganisationCommandTest()
    {
        _repository = new Mock<IOrganisationRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
    }
    [Fact]
    public async Task CreateOrganisation_ShouldReturnSuccess()
    {
        _repository.Setup(x => x.AddOrganisationAsync(
                It.IsAny<Organisation>()
        ));

        _unitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new CreateOrganisationCommandHandler(_repository.Object, _unitOfWork.Object);

        var result = await handler.Handle(
            new CreateOrganisationCommand("test", "test", Status.Active),
            CancellationToken.None
        );


        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        _repository.Verify(x => x.AddOrganisationAsync(It.IsAny<Organisation>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [MemberData(nameof(OrganisationTest.InvalidOrganisationsInputs), MemberType = typeof(OrganisationTest))]
    public async Task CreateOrganisation_ShouldReturnValidationError(string name, string slug, Status status)
    {
        var handler = new CreateOrganisationCommandHandler(_repository.Object, _unitOfWork.Object);

        var result = await handler.Handle(
            new CreateOrganisationCommand(name, slug, status),
            CancellationToken.None
        );

        result.IsFailure.Should().BeTrue();
        CommonTests.CheckSingleError(result, ErrorType.Validation);
        _repository.Verify(x => x.AddOrganisationAsync(It.IsAny<Organisation>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
