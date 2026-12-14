using Application.Interfaces;

using Domain;
using Domain.Entities;
using Domain.Enums;

using MediatR;

namespace Application.UseCases.Organisations.Commands;

public sealed record CreateOrganisationCommand(
    string Name, string Slug, Status Status
) : IRequest<Result<Guid>>;

public class CreateOrganisationCommandHandler : IRequestHandler<CreateOrganisationCommand, Result<Guid>>
{
    private readonly IOrganisationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateOrganisationCommandHandler(IOrganisationRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result<Guid>> Handle(CreateOrganisationCommand request, CancellationToken cancellationToken)
    {
        var organisation = Organisation.Create(request.Name, request.Slug, request.Status);

        if (organisation.IsFailure)
            return Result<Guid>.Failed(organisation.Errors);

        await _repository.AddOrganisationAsync(organisation.Value!, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(organisation.Value!.Id);
    }
}
