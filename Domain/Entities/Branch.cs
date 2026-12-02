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
        Location? location,
        Guid organisatinId)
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
        List<Error> erros = new();

        if (string.IsNullOrEmpty(name))
            erros.Add(Error.Validation("Name cannot be empty"));

        if (string.IsNullOrEmpty(slug))
            erros.Add(Error.Validation("Slug cannot be ampty"));

        if (organisatinId == Guid.Empty)
            erros.Add(Error.Validation("Organisation guid cannot be empty"));

        return erros.Count == 0 ?
            Result<Branch>.Success(new Branch(Guid.NewGuid(), name, slug, status, location, organisatinId)) :
            Result<Branch>.Failed(erros);
    }
}
