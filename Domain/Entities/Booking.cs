using Domain.Enums;

namespace Domain.Entities;

public class Booking : BaseEntity
{
    private Guid _branchId;
    private Guid _serviceId;
    private Guid? _resourceId;
    private DateTime _dateTime;
    private TimeSpan _duration;
    private BookingStatus _bookingStatus;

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
        _bookingStatus = resourceId is null ? BookingStatus.PendingDispatch : BookingStatus.Confirmed;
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
        return _bookingStatus != BookingStatus.Canceled && _bookingStatus != BookingStatus.Completed;
    }

    public Result Assign(Guid resourceId)
    {
        if (_resourceId is not null)
            return Result.Failed(Error.Conflict("Booking is already assigned"));

        if (resourceId == Guid.Empty)
            return Result.Failed(Error.Validation("Cannot assign an empty resource id"));

        return Transition(BookingStatus.PendingDispatch, BookingStatus.Confirmed);
    }

    public Result Start() => Transition(BookingStatus.Confirmed, BookingStatus.InProgress);

    public Result Complete() => Transition(BookingStatus.InProgress, BookingStatus.Completed);

    public Result Cancel()
    {
        if (!IsActive())
            return Result.Failed(Error.Conflict("Booking is already cancled or completed"));

        _bookingStatus = BookingStatus.Canceled;
        return Result.Success();
    }

    public DateTime GetDateTime() => _dateTime;

    public TimeSpan GetDuration() => _duration;

    public BookingStatus GetStatus() => _bookingStatus;

    public bool OverlapsWith(DateTime when, TimeSpan duration)
    {
        return _dateTime < when + duration && when < _dateTime + _duration;
    }

    public Guid? GetResorceId() => _resourceId;

    private Result Transition(BookingStatus expectedStatus, BookingStatus targetStatus)
    {
        if (_bookingStatus != expectedStatus)
            return Result.Failed(Error.Conflict($"Cannot transition booking from {_bookingStatus} to {targetStatus}"));

        _bookingStatus = targetStatus;

        return Result.Success();
    }
}
