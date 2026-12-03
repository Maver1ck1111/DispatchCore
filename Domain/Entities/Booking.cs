namespace Domain.Entities;

public class Booking : BaseEntity
{
    private Guid _branchId;
    private Guid _serviceId;
    private Guid? _resourceId;
    private DateTime _dateTime;
    
    private Booking(
        Guid id,
        Guid branchId,
        Guid serviceId,
        Guid? resourceId,
        DateTime dateTime
    )
    {
        _id = id;
        _branchId = branchId;
        _serviceId = serviceId;
        _resourceId = resourceId;
        _dateTime = dateTime;
    }

    public static Result<Booking> Create(Guid branchId, Guid serviceId, DateTime dateTime, Guid? resourceId = null)
    {
        return new ValidationBuilder()
            .NotEmpty(branchId, nameof(branchId))
            .NotEmpty(serviceId, nameof(serviceId))
            .Ensure(dateTime > DateTime.Now, "Date cannot be less than now")
            .Ensure(resourceId == null || resourceId != Guid.Empty, "Resource id cannot be empty")
            .ToResult(() => new Booking(Guid.NewGuid(), branchId, serviceId, resourceId, dateTime));
    }
}
