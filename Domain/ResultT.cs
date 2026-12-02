namespace Domain;

public class Result<T> : Result
{
    public T? Value { get; }
    
    private Result(T value) => Value = value;
    private Result(IEnumerable<Error> errors) : base(errors) { }
    
    public static Result<T> Success(T value) => new(value);
    public new static Result<T> Failed(Error error) => new([error]);
    public new static Result<T> Failed(IEnumerable<Error> errors) => new(errors);
}
