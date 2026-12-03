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
        Location? location)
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

    public Result AddWorkingHours(WorkingHours workingHours)
    {
        if (OverlapsWith(workingHours))
            return Result.Failed(Error.Conflict("Working hours cannot overlap anothers"));

        _workingDays.Add(workingHours);

        return Result.Success();
    }

    private bool OverlapsWith(WorkingHours workingHours)
    {
        int overLapsCount = _workingDays.Count(x => 
            x.DayOfWeek == workingHours.DayOfWeek &&
            x.StartTime < workingHours.EndTime &&
            workingHours.StartTime < x.EndTime);

        return overLapsCount != 0;
    }
}
