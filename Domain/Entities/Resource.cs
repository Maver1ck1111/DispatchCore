using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Resource : BaseEntity
{
    private string _name;
    private ResourceType _type;
    private Guid _branchId;
    private readonly List<NonWorkingDayTime> _nonWorkingDates = new();
    private readonly List<Guid> _servicesIds = new();

    private Resource(
        Guid id,
        string name,
        ResourceType type,
        Guid branchId)
    {
        Id = id;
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

    public bool IsReleatedToService(Guid serviceId) => _servicesIds.Any(x => x == serviceId);

    public void AddRelatedServcie(Guid serviceId) => _servicesIds.Add(serviceId);

    public Result AddNonWorkingDayTime(NonWorkingDayTime period)
    {
        if (OverlapsWith(period))
            return Result.Failed(Error.Conflict("Non working time cannot overlap another"));

        _nonWorkingDates.Add(period);
        return Result.Success();
    }

    public bool IsNotOnTimeOff(DateTime dateTime, TimeSpan forhowLong)
    {
        var endDateTime = dateTime.Add(forhowLong);

        return !_nonWorkingDates.Any(x =>
            x.StartDateTime < endDateTime &&
            dateTime < x.EndDateTime);
    }

    public List<(DateTime Start, DateTime End)> GetFreeSlots(
        DateTime shiftStart,
        DateTime shiftEnd,
        IEnumerable<(DateTime Start, DateTime End)>? externalBlocks = null)
    {
        var allBlocks = _nonWorkingDates
            .Select(x => (Start: x.StartDateTime, End: x.EndDateTime))
            .Concat(externalBlocks ?? [])
            .Where(x => x.Start < shiftEnd && shiftStart < x.End)
            .OrderBy(x => x.Start);

        var freeSlots = new List<(DateTime Start, DateTime End)>();
        var current = shiftStart;

        foreach (var block in allBlocks)
        {
            if (block.Start > current)
                freeSlots.Add((current, block.Start));

            if (block.End > current)
                current = block.End;
        }

        if (current < shiftEnd)
            freeSlots.Add((current, shiftEnd));

        return freeSlots;
    }

    private bool OverlapsWith(NonWorkingDayTime period)
    {
        int overlapsCount = _nonWorkingDates
            .Count(x => x.StartDateTime < period.EndDateTime && period.StartDateTime < x.EndDateTime);

        return overlapsCount != 0;
    }
}
