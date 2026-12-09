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

    public bool IsOpenAtDateTime(DateTime dateTime)
    {
        if (_nonWorkingDayTime.Any(x => x.StartDateTime < dateTime && dateTime < x.EndDateTime))
            return false;

        return _workingDays.Any(x => x.DayOfWeek == dateTime.DayOfWeek
            && x.StartTime.ToTimeSpan() <= dateTime.TimeOfDay && dateTime.TimeOfDay <= x.EndTime.ToTimeSpan());
    }

    public bool IsOpenDuring(DateTime startDateTime, TimeSpan duration)
    {
        var endTime = startDateTime.Add(duration);

        if (startDateTime.Date != endTime.Date)
            return false;

        if (_nonWorkingDayTime.Any(x => x.StartDateTime < endTime && startDateTime < x.EndDateTime))
            return false;

        return _workingDays.Any(x =>
            x.DayOfWeek == startDateTime.DayOfWeek &&
            x.StartTime.ToTimeSpan() <= startDateTime.TimeOfDay &&
            endTime.TimeOfDay <= x.EndTime.ToTimeSpan());
    }

    public Result AddWorkingHours(WorkingSchedule workingHours)
    {
        if (OverlapsWith(workingHours))
            return Result.Failed(Error.Conflict("Working hours cannot overlap anothers"));

        _workingDays.Add(workingHours);

        return Result.Success();
    }

    public bool IsActive() => _status == Status.Active;

    public Result<DateTime> CalculateEndDateTime(DateTime startDateTime, TimeSpan workDuration)
    {
        if (workDuration <= TimeSpan.Zero)
            return Result<DateTime>.Failed(Error.Validation("Work duration must be greater than zero"));

        if (_workingDays.Count == 0)
            return Result<DateTime>.Failed(Error.Conflict("Branch has no working schedule"));

        var remaining = workDuration;
        var cursor = startDateTime;
        const int maxDaysToSearch = 365;

        for (int day = 0; day < maxDaysToSearch; day++)
        {
            var dayShifts = _workingDays
                .Where(x => x.DayOfWeek == cursor.DayOfWeek)
                .OrderBy(x => x.StartTime);

            foreach (var shift in dayShifts)
            {
                var shiftStart = cursor.Date + shift.StartTime.ToTimeSpan();
                var shiftEnd = cursor.Date + shift.EndTime.ToTimeSpan();

                if (shiftEnd <= cursor)
                    continue;

                var slotStart = cursor > shiftStart ? cursor : shiftStart;

                if (_nonWorkingDayTime.Any(nw => nw.StartDateTime < shiftEnd && slotStart < nw.EndDateTime))
                    continue;

                var availableInShift = shiftEnd - slotStart;

                if (remaining <= availableInShift)
                    return Result<DateTime>.Success(slotStart + remaining);

                remaining -= availableInShift;
                cursor = shiftEnd;
            }

            cursor = cursor.Date.AddDays(1);
        }

        return Result<DateTime>.Failed(Error.Conflict("Cannot calculate end date within allowed range"));
    }

    private bool OverlapsWith(WorkingSchedule workingHours)
    {
        int overLapsCount = _workingDays.Count(x =>
            x.DayOfWeek == workingHours.DayOfWeek &&
            x.StartTime < workingHours.EndTime &&
            workingHours.StartTime < x.EndTime);

        return overLapsCount != 0;
    }
}
