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
    
    private static DispatchContext CreateCorrectDispatchContext(Status? status = null)
    {
        var branch = CommonFactory.CreateBranch(status: status);
        branch.AddWorkingHours(CommonFactory.CreateWorkingHours(DayOfWeek.Friday, new TimeOnly(0, 0), new TimeOnly(23, 00)));
        var service = CommonFactory.CreateService(branchId: branch.Id);

        var resource = CreateResourceWithConnections(branchId: branch.Id, serviceId: service.Id);
        
        var resources = new List<Resource>
        {
            resource
        };
        
        var when = new DateTime(new DateOnly(2029, 12, 7), new TimeOnly(10, 30)); // Friday

        return new DispatchContext(branch, resources, service, when);
    }

    private static DispatchContext CorrectDispatchContext = CreateCorrectDispatchContext();
    
    public static TheoryData<DispatchContext, string> InvalidDispatchContext => new()
    {
        {
            CreateCorrectDispatchContext(Status.Suspended),
            "Branch is suspended"
        },
        {
            CorrectDispatchContext with
            {
                Service = CommonFactory.CreateService(branchId:  Guid.NewGuid())
            },
            "Service is not related to the branch"
        },
        {
            CorrectDispatchContext with
            {
                Resources = new List<Resource>
                {
                    CommonFactory.CreateResource(branchId: CorrectDispatchContext.Branch.Id)
                }
            },
            "Service is not releated to any resoures"
        },
        {
            CorrectDispatchContext with
            {
                When = new DateTime(2028, 12,11)
            },
            "Can not book a service in non working hours"
        }, // Trying to book in non working day for branch
        {
            CorrectDispatchContext with
            {
                Resources = new List<Resource>
                {
                    CreateResourceWithConnections(
                        branchId: CorrectDispatchContext.Branch.Id,
                        serviceId: CorrectDispatchContext.Service.Id,
                        nonWorkingDayTime: CommonFactory.CreateNonWorkingDateTime(
                            start: new DateTime(new DateOnly(2029, 12, 6), new TimeOnly(10, 30)),
                            end: new DateTime(new DateOnly(2029, 12, 8), new TimeOnly(10, 30))))
                }
            },
            "Can not find free resource on this time"
        } // Trying to book in non working day for resource
    };

    [Theory]
    [MemberData(nameof(InvalidDispatchContext))]
    public void DispatchBookingWithConglictErrors(DispatchContext context, string errorText)
    {        
        var result = DispatchService.Dispatch(context);

        CommonTests.CheckSingleError(result, ErrorType.Conflict, errorText);
    }

    [Fact]
    public void BookService_ShouldReturnSucess()
    {
        var result = DispatchService.Dispatch(CreateCorrectDispatchContext());

        CommonTests.CheckSuccess(result);
    }
}
