using System.Collections;

namespace Domain;

public sealed class ValidationBuilder
{
    private readonly List<Error> _errors = [];
    public ValidationBuilder NotEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            _errors.Add(Error.Validation($"{fieldName} cannot be empty"));
        return this;
    }
    public ValidationBuilder NotEmpty(Guid value, string fieldName)
    {
        if (value == Guid.Empty)
            _errors.Add(Error.Validation($"{fieldName} cannot be empty"));
        return this;
    }
    public ValidationBuilder Ensure(bool condition, string message)
    {
        if (!condition)
            _errors.Add(Error.Validation(message));
        return this;
    }
    public ValidationBuilder NotBigger<T>(T smaller, string smallerFieldName, T bigger, string biggerFieldName)
        where T: IComparable<T>
    {
        if (smaller.CompareTo(bigger) > 0)
            _errors.Add(Error.Validation($"{smallerFieldName} cannot be bigger than {biggerFieldName}"));
        return this;
    }
    public Result<T> ToResult<T>(Func<T> factory) =>
        _errors.Count == 0 ? Result<T>.Success(factory()) : Result<T>.Failed(_errors);
}
