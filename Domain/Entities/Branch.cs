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
    private List<WorkingSchedule> _workingDays = new();
    private List<NonWorkingDayTime> _nonWorkingDayTime = new();
    
    private Branch(
        Guid id,
        string name,
        string slug,
        Status status,
        Guid organisatinId,
        Location? location)
    {
        Id = id;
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
    
    public bool IsWorking(DateTime startDateTime, TimeSpan duration)
    {
        var workingDay = _workingDays.FirstOrDefault(x => x.DayOfWeek == startDateTime.DayOfWeek);

        var endTime = startDateTime.Add(duration);
        
        if (workingDay is null)
            return false;

        if (_nonWorkingDayTime.Any(x => x.StartDateTime < endTime && startDateTime < x.EndDateTime))
            return false;

        if (!(workingDay.StartTime.ToTimeSpan() <= startDateTime.TimeOfDay && endTime.TimeOfDay <= workingDay.EndTime.ToTimeSpan() && endTime.DayOfWeek == workingDay.DayOfWeek))
            return false;

        return true;
    }

    public Result AddWorkingHours(WorkingSchedule workingHours)
    {
        if (OverlapsWith(workingHours))
            return Result.Failed(Error.Conflict("Working hours cannot overlap anothers"));

        _workingDays.Add(workingHours);

        return Result.Success();
    }

    public bool IsActive() => _status == Status.Active;

    private bool OverlapsWith(WorkingSchedule workingHours)
    {
        int overLapsCount = _workingDays.Count(x => 
            x.DayOfWeek == workingHours.DayOfWeek &&
            x.StartTime < workingHours.EndTime &&
            workingHours.StartTime < x.EndTime);

        return overLapsCount != 0;
    }
}
