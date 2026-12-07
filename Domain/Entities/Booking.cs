namespace Domain.Entities;

public class Booking : BaseEntity
{
    private Guid _branchId;
    private Guid _serviceId;
    private Guid? _resourceId;
    private DateTime _dateTime;
    private TimeSpan _duration;

    private Booking(
        Guid id,
        Guid branchId,
        Guid serviceId,
        Guid? resourceId,
        DateTime dateTime,
        TimeSpan duration
    )
    {
        Id = id;
        _branchId = branchId;
        _serviceId = serviceId;
        _resourceId = resourceId;
        _dateTime = dateTime;
        _duration = duration;
    }

    public static Result<Booking> Create(Guid branchId, Guid serviceId, DateTime dateTime, TimeSpan duration, Guid? resourceId = null)
    {
        return new ValidationBuilder()
            .NotEmpty(branchId, nameof(branchId))
            .NotEmpty(serviceId, nameof(serviceId))
            .Ensure(dateTime > DateTime.Now, "Date cannot be less than now")
            .Ensure(duration > TimeSpan.Zero, "Cannot book service without correct duration")
            .Ensure(resourceId == null || resourceId != Guid.Empty, "Resource id cannot be empty")
            .ToResult(() => new Booking(Guid.NewGuid(), branchId, serviceId, resourceId, dateTime, duration));
    }

    public bool IsActive()
    {
        return true;
    }

    public DateTime GetDateTime() => _dateTime;

    public TimeSpan GetDuration() => _duration;

    public bool OverlapsWith(DateTime when, TimeSpan duration)
    {
        return _dateTime < when + duration && when < _dateTime + _duration;
    }

    public Guid? GetResorceId() => _resourceId;
}
