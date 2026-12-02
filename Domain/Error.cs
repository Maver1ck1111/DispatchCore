using Domain.Enums;

namespace Domain;

public sealed record Error(string Description, ErrorType Type)
{
    public static Error Validation(string description) => new(description, ErrorType.Validation);
}
