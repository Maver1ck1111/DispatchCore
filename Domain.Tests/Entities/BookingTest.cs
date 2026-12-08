using Domain.Entities;
using Domain.Enums;

using FluentAssertions;

namespace Domain.Tests.Entities;

public class BookingTest
{
    public static TheoryData<Guid, Guid, DateTime, Guid?, TimeSpan> InvalidBookingInputs => new()
    {
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, null, new TimeSpan(-10, -10, 0) },
        { Guid.Empty, Guid.NewGuid(), DateTime.MaxValue, null, new TimeSpan(10, 10, 0) },
        { Guid.NewGuid(), Guid.Empty, DateTime.MaxValue, null, new TimeSpan(10, 10, 0)  },
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), null, new TimeSpan(10, 10, 0)  },
        { Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.Empty, new TimeSpan(10, 10, 0) }
    };

    [Theory]
    [MemberData(nameof(InvalidBookingInputs))]
    public void CreateBookingWithSingleValidationErrors(Guid branchId, Guid serviceId, DateTime dateTime, Guid? resourceId, TimeSpan duration)
    {
        var result = Booking.Create(branchId, serviceId, dateTime, duration, resourceId);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }

    [Fact]
    public void CreateBooking_ShouldReturnSuccess()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, new TimeSpan(10, 10, 0), Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }

    [Fact]
    public void AssignResourceTest_ShouldReturnSuccess()
    {
        var booking = CommonFactory.CreateBooking();
        var result = booking.Assign(Guid.NewGuid());

        CommonTests.CheckSuccess(result);
        booking.GetStatus().Should().Be(BookingStatus.Confirmed);
    }

    [Fact]
    public void InvariantsAssignResourceTest_ShouldReturnErrors()
    {
        var bookingWithExictingResourceId = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        var resultWithExictingResourceId = bookingWithExictingResourceId.Assign(Guid.NewGuid());

        CommonTests.CheckSingleError(resultWithExictingResourceId, ErrorType.Conflict);

        var correctBooking = CommonFactory.CreateBooking();
        var resultWithEmptyAssignId = correctBooking.Assign(Guid.Empty);

        CommonTests.CheckSingleError(resultWithEmptyAssignId, ErrorType.Validation);

        var canceldBooking = CommonFactory.CreateBooking();
        canceldBooking.Cancel();

        var resultWithCanceldBooking = canceldBooking.Assign(Guid.NewGuid());

        CommonTests.CheckSingleError(resultWithCanceldBooking, ErrorType.Conflict);

        var bookingWithStatusAnotherToPendingDispatch = CommonFactory.CreateBooking();
        bookingWithStatusAnotherToPendingDispatch.Assign(Guid.NewGuid());

        var resultWithStatusAnotherToPendingDispatch = bookingWithStatusAnotherToPendingDispatch.Assign(Guid.NewGuid());

        CommonTests.CheckSingleError(resultWithStatusAnotherToPendingDispatch, ErrorType.Conflict);
    }

    [Fact]
    public void StartTest_ShouldReturnSuccess()
    {
        var booking = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        var result = booking.Start();

        CommonTests.CheckSuccess(result);
        booking.GetStatus().Should().Be(BookingStatus.InProgress);
    }

    [Fact]
    public void InvariantsStartTest_ShouldReturnErrors()
    {
        var canceldBooking = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        canceldBooking.Cancel();

        var resultWithCanceldBooking = canceldBooking.Start();

        CommonTests.CheckSingleError(resultWithCanceldBooking, ErrorType.Conflict);

        var bookingWithStatusAnotherToConfirmed = CommonFactory.CreateBooking();
        var resultWithStatusAnotherToConfirmed = bookingWithStatusAnotherToConfirmed.Start();

        CommonTests.CheckSingleError(resultWithStatusAnotherToConfirmed, ErrorType.Conflict);
    }

    [Fact]
    public void CompleteTest_ShouldReturnSuccess()
    {
        var booking = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        booking.Start();
        var result = booking.Complete();

        CommonTests.CheckSuccess(result);
        booking.GetStatus().Should().Be(BookingStatus.Completed);
    }

    [Fact]
    public void InvariantsCompleteTest_ShouldReturnErrors()
    {
        var canceldBooking = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        canceldBooking.Cancel();

        var resultWithCanceldBooking = canceldBooking.Complete();

        CommonTests.CheckSingleError(resultWithCanceldBooking, ErrorType.Conflict);

        var bookingWithStatusAnotherToConfirmed = CommonFactory.CreateBooking();
        var resultWithStatusAnotherToConfirmed = bookingWithStatusAnotherToConfirmed.Complete();

        CommonTests.CheckSingleError(resultWithStatusAnotherToConfirmed, ErrorType.Conflict);
    }

    [Fact]
    public void CancelTest_ShouldReturnSuccess()
    {
        var booking = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        var result = booking.Cancel();

        CommonTests.CheckSuccess(result);
        booking.GetStatus().Should().Be(BookingStatus.Canceled);
    }

    [Fact]
    public void InvariantsCancelTest_ShouldReturnErrors()
    {
        var canceldBooking = CommonFactory.CreateBooking(resourceId: Guid.NewGuid());
        canceldBooking.Cancel();

        var resultWithCanceldBooking = canceldBooking.Cancel();

        CommonTests.CheckSingleError(resultWithCanceldBooking, ErrorType.Conflict);
    }
}
