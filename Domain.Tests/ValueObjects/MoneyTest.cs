using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Tests.ValueObjects;

public class MoneyTest
{
    [Fact]
    public void CreateMoneyWithValueLessThanZero_ShouldReturnValidationError()
    {
        var result = Money.Create(-10, Currency.EUR);

        CommonTests.CheckSingleError(result, ErrorType.Validation);
    }
    
    [Fact]
    public void CreateMonye_ShouldReturnSuccess()
    {
        var result = Money.Create(10, Currency.EUR);

        CommonTests.CheckSuccess(result);
    }
}
