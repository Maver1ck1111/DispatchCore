using Domain.Enums;

namespace Domain;

public sealed record Error(string Description, ErrorType Type)
{
    public static Error Validation(string description) => new(description, ErrorType.Validation);
    public static Error Conflict(string description) => new(description, ErrorType.Conflict);
    public static Error NotFound(string description) => new(description, ErrorType.NotFound);
}
