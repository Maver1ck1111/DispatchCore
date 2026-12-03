using Domain.Enums;
using Domain.ValueObjects;

namespace Domain;

public class Branch : BaseEntity
{
    private string _name;
    private string _slug;
    private Status _status;
    private Location? _location;
    private Guid _organisationId;
    private List<WorkingHours> _workingDays = new();

    private Branch(
        Guid id,
        string name,
        string slug,
        Status status,
        Guid organisatinId,
        Location? location = null)
    {
        _id = id;
        _name = name;
        _slug = slug;
        _status = status;
        _location = location;
        _organisationId = organisatinId;
    }

    public static Result<Branch> Create(
        string name,
        string slug,
        Status status,
        Guid organisatinId,
        Location? location = null)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(slug, nameof(slug))
            .NotEmpty(organisatinId, nameof(organisatinId))
            .ToResult(() => new Branch(Guid.NewGuid(), name, slug, status, organisatinId, location));
    }
}
