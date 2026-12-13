using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

using FluentAssertions;

namespace Domain.Tests.Entities;

public class ServiceTest
{
    public static TheoryData<string, Money, TimeSpan, Guid, DispatchPolicy, bool, BookingWindow> InvalidSercicesInputs => new()
    {
        { string.Empty, Money.Create(10, Currency.UAH).Value!,
            new TimeSpan(22, 22, 22), Guid.NewGuid(),
            DispatchPolicy.Manual(), false, CommonFactory.CreateBookingWindow() },
        { "test", Money.Create(10, Currency.UAH).Value!,
            new TimeSpan(-22, -22, -22), Guid.NewGuid(),
            DispatchPolicy.Manual(), false, CommonFactory.CreateBookingWindow() },
        { "test", Money.Create(10, Currency.UAH).Value!,
            new TimeSpan(22, 22, 22), Guid.Empty,
            DispatchPolicy.Manual(), false,
            CommonFactory.CreateBookingWindow()},

    };

    [Theory]
    [MemberData(nameof(InvalidSercicesInputs))]
    public void CreateServiceWithSingleErrors(
            string name, Money cost,
            TimeSpan time, Guid branchId,
            DispatchPolicy policy, bool allowMultiDay,
            BookingWindow bookingWindow)
    {
        var result = Service.Create(name, cost, time, branchId, policy, allowMultiDay, bookingWindow);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }

    [Fact]
    public void CreateServiceWithIncorrectValues_ShouldReturnValidationErrors()
    {
        var result = Service.Create(
            string.Empty, Money.Create(10, Currency.UAH).Value!,
            new TimeSpan(-22, -22, -22),
            Guid.Empty, DispatchPolicy.Manual(), false,
            CommonFactory.CreateBookingWindow());

        CommonTests.CheckMiltpleErrors(result, 3, ErrorType.Validation);
    }

    [Fact]
    public void CreateService_ShouldReturnSuccess()
    {
        var result = Service.Create(
            "test", Money.Create(10, Currency.UAH).Value!,
            new TimeSpan(22, 22, 22), Guid.NewGuid(),
            DispatchPolicy.Manual(), false,
            CommonFactory.CreateBookingWindow());

        CommonTests.CheckSuccess(result);
    }

    public static TheoryData<BookingWindow, DateTime, DateTime> IncorectBookingsDates => new()
    {
        {
            CommonFactory.CreateBookingWindow(),
            new DateTime(new DateOnly(2039, 12, 13), new TimeOnly(12, 30)),
            new DateTime(new DateOnly(2039, 12, 13), new TimeOnly(12, 20))
        }, // Trying to book in ten minutes before
        {
            CommonFactory.CreateBookingWindow(),
            new DateTime(new DateOnly(2040, 12, 13), new TimeOnly(12, 30)),
            new DateTime(new DateOnly(2039, 12, 13), new TimeOnly(12, 20))
        } // Trying to book a year in advance
    };

    [Theory]
    [MemberData(nameof(IncorectBookingsDates))]
    public void CheckIsIsWithinWindow_ShouldReturnFalse(BookingWindow window, DateTime bookingDateTime, DateTime now)
    {
        var service = CommonFactory.CreateService(bookingWindow: window);

        var result = service.IsWithinWindow(bookingDateTime, now);

        result.Should().BeFalse();
    }

    [Fact]
    public void CheckIsIsWithinWindow_ShouldReturnTrue()
    {
        var service = CommonFactory.CreateService();

        var result = service.IsWithinWindow(
            new DateTime(new DateOnly(2040, 12, 13), new TimeOnly(10, 0)),
            new DateTime(new DateOnly(2040, 12, 12), new TimeOnly(10, 20)));

        result.Should().BeTrue();
    }
}
