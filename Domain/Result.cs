namespace Domain;

public class Result
{
    private readonly List<Error> _errors = [];
    public IReadOnlyList<Error> Errors => _errors;
    public bool IsSuccess => _errors.Count == 0;
    public bool IsFailure => !IsSuccess;
    
    protected Result(IEnumerable<Error> errors)
    {
        _errors = errors.ToList();
    }
    protected Result() {}

    public static Result Success() => new();
    public static Result Failed(Error error) => new([error]);
    public static Result Failed(IEnumerable<Error> errors) => new(errors);
}
