using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests;

public class MoneyTest
{
    [Fact]
    public void CreateMoneyWithValueLessThanZero_ShouldReturnValidationError()
    {
        var result = Money.Create(-10, Currency.EUR);

        CommonTests.CheckSingleValidationError(result);
    }
    
    [Fact]
    public void CreateMonye_ShouldReturnSuccess()
    {
        var result = Money.Create(10, Currency.EUR);

        CommonTests.CheckSuccess(result);
    }
}
