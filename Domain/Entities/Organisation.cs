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
        List<Error> erros = new();

        if (string.IsNullOrEmpty(name))
            erros.Add(Error.Validation("Name cannot be empty"));

        if (string.IsNullOrEmpty(slug))
            erros.Add(Error.Validation("Slug cannot be ampty"));

        return erros.Count == 0 ?
            Result<Organisation>.Success(new Organisation(Guid.NewGuid(), name, slug, status)) :
            Result<Organisation>.Failed(erros);
    }
}
