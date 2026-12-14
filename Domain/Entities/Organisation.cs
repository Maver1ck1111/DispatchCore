using Domain.Enums;

namespace Domain.Entities;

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
        Id = id;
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

    public string GetName() => new(_name);
    public string GetSlug() => new(_slug);
    public Status GetStatus() => _status;
}
