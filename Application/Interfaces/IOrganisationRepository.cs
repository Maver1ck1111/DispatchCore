using Domain;
using Domain.Entities;

namespace Application.Interfaces;

public interface IOrganisationRepository
{
    Task AddOrganisationAsync(Organisation organisation, CancellationToken cancellationToken = default);
    Task<Organisation?> GetOrganisationByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
