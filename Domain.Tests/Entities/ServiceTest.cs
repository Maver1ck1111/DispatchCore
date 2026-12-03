using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests;

public class ServiceTest
{
    [Fact]
    public void CreateServiceWithEmptyName_ShouldReturnValidationError()
    {
        var result = Service.Create(string.Empty, Money.Create(10, Currency.UAH).Value!, new TimeSpan(22, 22, 22));

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateServiceWithTimeLessThanZero_ShouldReturnValidationError()
    {
        var result = Service.Create("test", Money.Create(10, Currency.UAH).Value!, new TimeSpan(-22, -22, -22));

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateServiceWithIncorrectValues_ShouldReturnValidationErrors()
    {
        var result = Service.Create(string.Empty, Money.Create(10, Currency.UAH).Value!, new TimeSpan(-22, -22, -22));

        CommonTests.CheckMiltpleValidationErrors(result, 2);
    }
    
    [Fact]
    public void CreateService_ShouldReturnSuccess()
    {
        var result = Service.Create("test", Money.Create(10, Currency.UAH).Value!, new TimeSpan(22, 22, 22));

        CommonTests.CheckSuccess(result);
    }
}
