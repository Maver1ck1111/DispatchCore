using Domain.Entities;
using Domain.Services.DispatchStrategies;

using FluentAssertions;

namespace Domain.Tests.Services.DispatchStrategies;

public class DispatchStrategiesTest
{
    private DispatchStrategyContext CreateTestDispatchStrategyContext()
    {
        var resources = new List<Resource>
        {
            CommonFactory.CreateResource(),
            CommonFactory.CreateResource(),
            CommonFactory.CreateResource(),
        };

        var bookings = new List<Booking>
        {
            CommonFactory.CreateBooking(
                resourceId: resources[0].Id,
                dateTime: new DateTime(new DateOnly(2050, 12, 7), new TimeOnly(10, 0)),
                duration: new TimeSpan(1,0,0)),

            CommonFactory.CreateBooking(
                resourceId: resources[0].Id,
                dateTime: new DateTime(new DateOnly(2050, 12, 7), new TimeOnly(12, 0)),
                duration: new TimeSpan(1,0,0)),

            CommonFactory.CreateBooking(
                resourceId: resources[1].Id,
                dateTime: new DateTime(new DateOnly(2050, 12, 7), new TimeOnly(13, 0)),
                duration: new TimeSpan(0,10,0))
        };

        var when = new DateTime(new DateOnly(2050, 12, 7), new TimeOnly(13, 20));
        var duration = new TimeSpan(4, 30, 0);

        return new DispatchStrategyContext(resources, bookings, when, duration);
    }

    [Fact]
    public void CheckLeastLoadedStrategy()
    {
        var context = CreateTestDispatchStrategyContext();
        var resource = new LeastLoadedDispatchStrategy().SelectResource(context);

        resource.Id.Should().Be(context.AvailableResources[2].Id);
    }

    [Fact]
    public void CheckMostLoadedStrategy()
    {
        var context = CreateTestDispatchStrategyContext();
        var resource = new MostLoadedDispatchStrategy().SelectResource(context);

        resource.Id.Should().Be(context.AvailableResources[0].Id);
    }

    [Fact]
    public void CheckMinimalGapStrategy()
    {
        var context = CreateTestDispatchStrategyContext();
        var resource = new MinimalGapDispatchStrategy().SelectResource(context);

        resource.Id.Should().Be(context.AvailableResources[1].Id);
    }

    //Fastest dispatch
    private DispatchStrategyContext CreateTestDispatchStrategyContextForFastestStrategy()
    {
        var context = CreateTestDispatchStrategyContext();

        var branch = CommonFactory.CreateBranchWithSchedule(CommonFactory.CreateWorkingHours(DayOfWeek.Wednesday, new TimeOnly(10, 0), new TimeOnly(18, 0)));
        var when = new DateTime(new DateOnly(2050, 12, 7), new TimeOnly(10, 20));

        return new DispatchStrategyContext(context.AvailableResources, context.ExistingBookings, when, context.Duration, branch);
    }

    [Fact]
    public void CheckFastestDispatchStrategy()
    {
        var context = CreateTestDispatchStrategyContextForFastestStrategy();

        var resource = new FastestDispatchStrategy().SelectResource(context);
        resource.Id.Should().Be(context.AvailableResources[2].Id);
    }
}

