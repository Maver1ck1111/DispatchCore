using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests;

public class ServiceTest
{
    [Fact]
    public void CreateServiceWithEmptyName_ShouldReturnValidationError()
    {
        var result = Service.Create(string.Empty, Money.Create(10, Currency.UAH).Value!, 10, Guid.NewGuid());

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateServiceWithEmptyResourceId_ShouldReturnValidationError()
    {
        var result = Service.Create("test", Money.Create(10, Currency.UAH).Value!, 10, Guid.Empty);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateServiceWithTimeLessThanZero_ShouldReturnValidationError()
    {
        var result = Service.Create("test", Money.Create(10, Currency.UAH).Value!, -10, Guid.NewGuid());

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateServiceWithIncorrectValues_ShouldReturnValidationErrors()
    {
        var result = Service.Create(string.Empty, Money.Create(10, Currency.UAH).Value!, -10, Guid.Empty);

        CommonTests.CheckMiltpleValidationErrors(result, 3);
    }
    
    [Fact]
    public void CreateService_ShouldReturnSuccess()
    {
        var result = Service.Create("test", Money.Create(10, Currency.UAH).Value!, 10, Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
