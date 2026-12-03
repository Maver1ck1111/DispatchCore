using Domain.Enums;

namespace Domain.ValueObjects;

public sealed record Money
{
    public decimal Value { get; }
    public Currency Currency { get; }
    
    private Money(decimal value, Currency currency)
    {
        Value = value;
        Currency = currency;
    }

    public static Result<Money> Create(decimal value, Currency currency)
    {
        return new ValidationBuilder()
            .Ensure(value > 0, "Value can not be less than zero")
            .ToResult(() => new Money(value, currency));
    }
}
