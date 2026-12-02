using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Resource : BaseEntity
{
    private string _name;
    private ResourceType _type;
    private Guid _branchId;
    private readonly List<NonWorkingDayTime>? _nonWorkingDates = null;
    
    private Resource(
        Guid id,
        string name,
        ResourceType type,
        Guid branchId,
        List<NonWorkingDayTime>? nonWorkingDays = null)
    {
        _id = id;
        _name = name;
        _type = type;
        _branchId = branchId;
        _nonWorkingDates = nonWorkingDays;
    }

    public static Result<Resource> Create(string name, ResourceType type, Guid branchId, List<NonWorkingDayTime>? nonWorkingDays = null)
    {
        List<Error> errors = new();

        if (string.IsNullOrEmpty(name))
            errors.Add(Error.Validation("Name cannot be empty"));

        if (branchId == Guid.Empty)
            errors.Add(Error.Validation("BranchId cannot be null"));

        return errors.Count == 0 ?
            Result<Resource>.Success(new Resource(Guid.NewGuid(), name, type, branchId, nonWorkingDays)) :
            Result<Resource>.Failed(errors);
    }
}
