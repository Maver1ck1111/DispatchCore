using Domain.Entities;
using Domain.Enums;
using Domain.Services;
using Domain.Services.Context;
using Domain.ValueObjects;

namespace Domain.Tests.Services;

public class DispatchServiceTest
{
    private static Resource CreateResourceWithConnections(
        Guid? branchId = null,
        Guid? serviceId = null,
        NonWorkingDayTime? nonWorkingDayTime = null)
    {
        var resource = CommonFactory.CreateResource(branchId: branchId);
        if (serviceId is not null)
            resource.AddRelatedServcie(serviceId.Value);
        if (nonWorkingDayTime is not null)
            resource.AddNonWorkingDayTime(nonWorkingDayTime);
        return resource;
    }

    private static ManualDispatchContext CreateCorrectManualDispatchContext(Status? status = null)
    {
        var branch = CommonFactory.CreateBranch(status: status);
        branch.AddWorkingHours(CommonFactory.CreateWorkingHours(DayOfWeek.Friday, new TimeOnly(0, 0), new TimeOnly(23, 00)));
        var service = CommonFactory.CreateService(
            branchId: branch.Id,
            bookingWindow:
                CommonFactory.CreateBookingWindow(
                    maxAdvancedTime: new TimeSpan(100000, 0, 0, 0)));

        var resource = CreateResourceWithConnections(branchId: branch.Id, serviceId: service.Id);

        var resources = new List<Resource>
        {
            resource
        };

        var when = new DateTime(new DateOnly(2029, 12, 7), new TimeOnly(10, 30)); // Friday

        return new ManualDispatchContext(branch, resources, service, when);
    }

    private static ManualDispatchContext CorrectManualDispatchContext = CreateCorrectManualDispatchContext();

    public static TheoryData<ManualDispatchContext, string> InvalidManualDispatchContext => new()
    {
        {
            CreateCorrectManualDispatchContext(Status.Suspended),
            "Cannot book with suspended branch"
        },
        {
            CorrectManualDispatchContext with
            {
                Service = CommonFactory.CreateService(branchId:  Guid.NewGuid(), bookingWindow: CommonFactory.CreateBookingWindow(
                    maxAdvancedTime: new TimeSpan(100000, 0, 0, 0)
                ))
            },
            "Service is not related to the branch"
        },
        {
            CorrectManualDispatchContext with
            {
                Resources = new List<Resource>
                {
                    CommonFactory.CreateResource(branchId: CorrectManualDispatchContext.Branch.Id)
                }
            },
            "Service is not releated to any resoures"
        },
        {
            CorrectManualDispatchContext with
            {
                When = new DateTime(2028, 12,11)
            },
            "Can not book a service in non working hours"
        }, // Trying to book in non working day for branch
        {
            CorrectManualDispatchContext with
            {
                Resources = new List<Resource>
                {
                    CreateResourceWithConnections(
                        branchId: CorrectManualDispatchContext.Branch.Id,
                        serviceId: CorrectManualDispatchContext.Service.Id,
                        nonWorkingDayTime: CommonFactory.CreateNonWorkingDateTime(
                            start: new DateTime(new DateOnly(2029, 12, 6), new TimeOnly(10, 30)),
                            end: new DateTime(new DateOnly(2029, 12, 8), new TimeOnly(10, 30))))
                }
            },
            "Can not find free resource on this time"
        } // Trying to book in non working day for resource
    };

    [Theory]
    [MemberData(nameof(InvalidManualDispatchContext))]
    public void ManualDispatchBookingWithConglictErrors(ManualDispatchContext context, string errorText)
    {
        var result = DispatchService.ManualDispatch(context);

        CommonTests.CheckSingleError(result, ErrorType.Conflict, errorText);
    }

    [Fact]
    public void ManualBookService_ShouldReturnSucess()
    {
        var result = DispatchService.ManualDispatch(CreateCorrectManualDispatchContext());

        CommonTests.CheckSuccess(result);
    }

    private static ExplicitDispatchContext CreateCorrectExplicitDispatchContext(Status? status = null)
    {
        var branch = CommonFactory.CreateBranch(status: status);
        branch.AddWorkingHours(CommonFactory.CreateWorkingHours(DayOfWeek.Friday, new TimeOnly(0, 0), new TimeOnly(23, 00)));
        var service = CommonFactory.CreateService(
            branchId: branch.Id,
            dispatchPolicy: DispatchPolicy.ExplicitOnly(),
            bookingWindow: CommonFactory.CreateBookingWindow(maxAdvancedTime: new TimeSpan(100000, 0, 0)));

        var resource = CreateResourceWithConnections(branchId: branch.Id, serviceId: service.Id);

        var bookings = new List<Booking>
        {
            CommonFactory.CreateBooking(
                dateTime: new DateTime(new DateOnly(2029, 12, 7), new TimeOnly(10, 0)),
                duration: new TimeSpan(1,0,0),
                resourceId: resource.Id)
        };

        var when = new DateTime(new DateOnly(2029, 12, 7), new TimeOnly(13, 30)); // Friday

        return new ExplicitDispatchContext(branch, service, bookings, resource, when);
    }

    private static ExplicitDispatchContext CorrectExplicitDispatch = CreateCorrectExplicitDispatchContext();

    public static TheoryData<ExplicitDispatchContext, string> InvalidExplicitDispatchContext => new()
    {
        {
            CreateCorrectExplicitDispatchContext(Status.Suspended),
            "Cannot book with suspended branch"
        }, // cannot book with suspended branch
        {
            CorrectExplicitDispatch with
            {
                Service = CommonFactory.CreateService(branchId:  Guid.NewGuid(), dispatchPolicy: DispatchPolicy.ExplicitOnly(), bookingWindow:
                    CommonFactory.CreateBookingWindow(maxAdvancedTime: new TimeSpan(100000, 0, 0, 0)))
            },
            "Service is not related to the branch"
        }, // cannot book with service is not releated to branch
        {
            CorrectExplicitDispatch with
            {
                Resource = CreateResourceWithConnections(
                        branchId: CorrectExplicitDispatch.Branch.Id,
                        serviceId: CorrectExplicitDispatch.Service.Id,
                        nonWorkingDayTime: CommonFactory.CreateNonWorkingDateTime(
                            start: new DateTime(new DateOnly(2029, 12, 6), new TimeOnly(10, 30)),
                            end: new DateTime(new DateOnly(2029, 12, 8), new TimeOnly(10, 30))))
            }, "Cannot book service on not working days"
        }, // cannot book in non working resource time
        {
            CorrectExplicitDispatch with
            {
                Resource = CommonFactory.CreateResource(branchId: CorrectExplicitDispatch.Branch.Id)
            }, "Resource is not related to service"
        }, // service is not related to resource
        {
            CorrectExplicitDispatch with
            {
                When = new DateTime(new DateOnly(2029, 12, 7), new TimeOnly(9, 30)),
            }, "Cannot book for this resource, because it is already taken"
        } // cannot book with another active booking in the same time
    };

    [Theory]
    [MemberData(nameof(InvalidExplicitDispatchContext))]
    public void ExplicitDispatchBookingWithConglictErrors(ExplicitDispatchContext context, string errorText)
    {
        var result = DispatchService.ExplicitDispatch(context);

        CommonTests.CheckSingleError(result, ErrorType.Conflict, errorText);
    }

    [Fact]
    public void ExplicitBookService_ShouldReturnSucess()
    {
        var result = DispatchService.ExplicitDispatch(CorrectExplicitDispatch);

        CommonTests.CheckSuccess(result);
    }
}
