using Domain.Entities;

namespace Domain.Tests.Entities;

public class BookingTest
{
    [Fact]
    public void CreateBookingWithEmptyBranchId_ShouldReturnValdaitionError()
    {
        var result = Booking.Create(Guid.Empty, Guid.NewGuid(), DateTime.MaxValue);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBookingWithEmptyServiceId_ShouldReturnValdaitionError()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.Empty, DateTime.MaxValue);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBookingWithIncorrectDateTime_ShouldReturnValdaitionError()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MinValue);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBookingWithEmptyResourceId_ShouldReturnValdaitionError()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.Empty);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateBooking_ShouldReturnSuccess()
    {
        var result = Booking.Create(Guid.NewGuid(), Guid.NewGuid(), DateTime.MaxValue, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
