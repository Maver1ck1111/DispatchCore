using Domain.Entities;
using Domain.Enums;

namespace Application.DTOs.Response;

public record OrganisationResponse(Guid Id, string Name, string Slug, Status Status);

public static class OrganisationExtension
{
    public static OrganisationResponse ToResponse(this Organisation organisation) =>
        new OrganisationResponse(organisation.Id, organisation.GetName(), organisation.GetSlug(), organisation.GetStatus());
}
