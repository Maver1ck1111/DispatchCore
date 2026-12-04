using Domain.Entities;
using Domain.Services.Context;

namespace Domain.Services;

public static class DispatchService
{
    public static Result<Booking> Dispatch(DispatchContext context)
    {
        var branch = context.Branch;
        var service = context.Service;
        var when = context.When;
        var resources = context.Resources;

        Guid serviceId = service.Id;
        Guid branchId = branch.Id;

        TimeSpan duration = service.GetDuration();
        
        if (!service.IsReleatedToBranch(branchId))
            return Result<Booking>.Failed(Error.Conflict("Service is not related to the branch"));

        if (!branch.IsActive())
            return Result<Booking>.Failed(Error.Conflict("Branch is suspended"));

        if (!branch.IsWorking(when, duration))
            return Result<Booking>.Failed(Error.Conflict("Can not book a service in non working hours"));

        var capableResources = resources.Where(x => x.IsReleatedToService(serviceId)).ToList();
        if (!capableResources.Any())
            return Result<Booking>.Failed(Error.Conflict("Service is not releated to any resoures"));

        var availableResources = capableResources.Where(x => x.IsNotOnTimeOff(when, duration)).ToList();
        if (!availableResources.Any())
            return Result<Booking>.Failed(Error.Conflict("Can not find free resource on this time"));

        return Booking.Create(branchId, serviceId, when);
    }
}
