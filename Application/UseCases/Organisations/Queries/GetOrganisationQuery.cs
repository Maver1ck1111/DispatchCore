using Application.DTOs.Response;
using Application.Interfaces;

using Domain;

using MediatR;

namespace Application.UseCases.Organisations.Queries;

public record GetOrganisationQuery(Guid Id) : IRequest<Result<OrganisationResponse>>;

public class GetOrganisationQueryHandler : IRequestHandler<GetOrganisationQuery, Result<OrganisationResponse>>
{
    private readonly IOrganisationRepository _repository;
    public GetOrganisationQueryHandler(IOrganisationRepository repository)
    {
        _repository = repository;
    }
    public async Task<Result<OrganisationResponse>> Handle(GetOrganisationQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            return Result<OrganisationResponse>.Failed(Error.Validation("Cannot find organisation with empty id"));

        var organisation = await _repository.GetOrganisationByIdAsync(request.Id, cancellationToken);

        if (organisation is null)
            return Result<OrganisationResponse>.Failed(Error.NotFound("Can not found an entity"));

        return Result<OrganisationResponse>.Success(organisation.ToResponse());
    }
}
