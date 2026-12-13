using Domain.Entities;
using Domain.Enums;
using Domain.Factories;
using Domain.Services.Context;
using Domain.Services.DispatchStrategies;

namespace Domain.Services;

public static class DispatchService
{
    public static Result<Booking> ManualDispatch(ManualDispatchContext context)
    {
        var service = context.Service;

        if (service.GetDispatchType() != DispatchType.Manual)
            return Result<Booking>.Failed(Error.Validation("Service dispatch type is not manual"));

        var branch = context.Branch;
        var when = context.When;
        var resources = context.Resources;

        Guid serviceId = service.Id;
        Guid branchId = branch.Id;

        TimeSpan duration = service.GetDuration();

        var validatedBranch = ValidateBranchAndService(service, branch, when, duration);

        if (validatedBranch.IsFailure)
            return Result<Booking>.Failed(validatedBranch.Errors);

        var validatedResources = ValidateResources(resources, service.Id, when, duration);
        if (validatedResources.IsFailure)
            return Result<Booking>.Failed(validatedResources.Errors);

        return Booking.Create(branchId, serviceId, when, duration);
    }


    public static Result<Booking> ExplicitDispatch(ExplicitDispatchContext context)
    {
        var service = context.Service;

        if (service.GetDispatchType() != DispatchType.Explicit)
            return Result<Booking>.Failed(Error.Validation("Service dispatch type is not explicit"));

        var branch = context.Branch;
        var resource = context.Resource;
        var when = context.When;

        Guid serviceId = service.Id;
        Guid branchId = branch.Id;
        Guid resourceId = resource.Id;

        TimeSpan duration = service.GetDuration();

        var validatedBranch = ValidateBranchAndService(service, branch, when, duration);

        if (validatedBranch.IsFailure)
            return Result<Booking>.Failed(validatedBranch.Errors);

        if (!resource.IsReleatedToService(serviceId))
            return Result<Booking>.Failed(Error.Conflict("Resource is not related to service"));

        if (!resource.IsNotOnTimeOff(when, duration))
            return Result<Booking>.Failed(Error.Conflict("Cannot book service on not working days"));

        if (!AvailabilityService.IsAvailable(context.ExictingBookings, resourceId, when, duration))
            return Result<Booking>.Failed(Error.Conflict("Cannot book for this resource, because it is already taken"));

        return Booking.Create(branchId, serviceId, when, duration, resourceId);
    }

    public static Result<Booking> StrategyDispatch(StrategyDispatchContext context)
    {
        var service = context.Service;

        if (service.GetDispatchType() != DispatchType.AutoAssign)
            return Result<Booking>.Failed(Error.Validation("Service dispatch type is not strategy"));

        var branch = context.Branch;
        var when = context.When;
        var duration = context.Duration;
        var resources = context.Resources;
        var exictingBookings = context.ExictingBookings;

        Guid branchId = branch.Id;
        Guid serviceId = service.Id;

        var validatedBranch = ValidateBranchAndService(service, branch, when, duration);

        if (validatedBranch.IsFailure)
            return Result<Booking>.Failed(validatedBranch.Errors);

        var validatedResources = ValidateResources(resources, serviceId, when, duration);

        if (validatedResources.IsFailure)
            return Result<Booking>.Failed(validatedResources.Errors);

        var filteredResources = validatedResources.Value!;

        filteredResources = filteredResources.Where(x =>
            AvailabilityService.IsAvailable(exictingBookings, x.Id, when, duration)).ToList();

        var strategy = StrategiesFactory.CreateStrategy(service.GetStrategyType()!.Value);

        var resource = strategy.SelectResource(new DispatchStrategyContext(filteredResources, exictingBookings, when, duration, branch));

        return resource is null
            ? Result<Booking>.Failed(Error.Conflict("Cannot assign a resource")) :
            Booking.Create(branchId, serviceId, when, duration, resource.Id);
    }

    private static Result<List<Resource>> ValidateResources(IReadOnlyList<Resource> resources, Guid serviceId, DateTime when, TimeSpan duration)
    {
        var capableResources = resources.Where(x => x.IsReleatedToService(serviceId)).ToList();
        if (!capableResources.Any())
            return Result<List<Resource>>.Failed(Error.Conflict("Service is not releated to any resoures"));

        var availableResources = capableResources.Where(x => x.IsNotOnTimeOff(when, duration)).ToList();
        if (!availableResources.Any())
            return Result<List<Resource>>.Failed(Error.Conflict("Can not find free resource on this time"));

        return Result<List<Resource>>.Success(availableResources);
    }

    private static Result ValidateBranchAndService(Service service, Branch branch, DateTime when, TimeSpan duration)
    {
        if (!service.IsWithinWindow(when, DateTime.Now))
            return Result<Booking>.Failed(Error.Conflict("Can not book because the date is too distant or too close"));

        if (!service.IsReleatedToBranch(branch.Id))
            return Result<Booking>.Failed(Error.Conflict("Service is not related to the branch"));

        if (!branch.IsActive())
            return Result<Booking>.Failed(Error.Conflict("Cannot book with suspended branch"));

        var isOpen = service.IsAllowMultiDay() ? branch.IsOpenAtDateTime(when) : branch.IsOpenDuring(when, duration);

        if (!isOpen)
            return Result<Booking>.Failed(Error.Conflict("Can not book a service in non working hours"));

        return Result.Success();
    }
}
