using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Resource : BaseEntity
{
    private string _name;
    private ResourceType _type;
    private Guid _branchId;
    private readonly List<NonWorkingDayTime> _nonWorkingDates = new();
    private readonly List<Service> _services = new();
    
    private Resource(
        Guid id,
        string name,
        ResourceType type,
        Guid branchId)
    {
        _id = id;
        _name = name;
        _type = type;
        _branchId = branchId;
    }

    public static Result<Resource> Create(string name, ResourceType type, Guid branchId)
    {
        return new ValidationBuilder()
            .NotEmpty(name, nameof(name))
            .NotEmpty(branchId, nameof(branchId))
            .ToResult(() => new Resource(Guid.NewGuid(), name, type, branchId));
    }
}
