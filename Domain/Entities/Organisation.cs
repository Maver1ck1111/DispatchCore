using Domain.Enums;

namespace Domain;

public class Organisation : BaseEntity
{
    private string _name;
    private string _slug;
    private Status _status;

    private Organisation(
          Guid id,
          string name,
          string slug,
          Status status
        )
    {
        _id = id;
        _name = name;
        _slug = slug;
        _status = status;
    }

    public static Result<Organisation> Create(
        string name,
        string slug,
        Status status
    )
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(slug, nameof(slug))
            .ToResult(() => new Organisation(Guid.NewGuid(), name, slug, status));
    }
}
