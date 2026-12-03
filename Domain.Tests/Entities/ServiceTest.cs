using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests.Entities;

public class ServiceTest
{
    public static TheoryData<string, Money, TimeSpan, Guid> InvalidSercicesInputs => new()
    {
        { string.Empty, Money.Create(10, Currency.UAH).Value!, new TimeSpan(22, 22, 22), Guid.NewGuid() },
        { "test", Money.Create(10, Currency.UAH).Value!, new TimeSpan(-22, -22, -22), Guid.NewGuid() },
        { "test", Money.Create(10, Currency.UAH).Value!, new TimeSpan(22, 22, 22), Guid.Empty },
        
    };
    
    [Theory]
    [MemberData(nameof(InvalidSercicesInputs))]
    public void CreateServiceWithSingleErrors(string name, Money cost, TimeSpan time, Guid branchId)
    {
        var result = Service.Create(name, cost, time, branchId);
        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateServiceWithIncorrectValues_ShouldReturnValidationErrors()
    {
        var result = Service.Create(string.Empty, Money.Create(10, Currency.UAH).Value!, new TimeSpan(-22, -22, -22), Guid.Empty);

        CommonTests.CheckMiltpleErrors(result, 3, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateService_ShouldReturnSuccess()
    {
        var result = Service.Create("test", Money.Create(10, Currency.UAH).Value!, new TimeSpan(22, 22, 22), Guid.NewGuid());

        CommonTests.CheckSuccess(result);
    }
}
