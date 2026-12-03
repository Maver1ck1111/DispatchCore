namespace Domain;

public class Result<T> : Result
{
    public T? Value { get; }
    
    private Result(T value) => Value = value;
    private Result(IEnumerable<Error> errors) : base(errors) { }
    
    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failed(Error error) => new([error]);
    public static Result<T> Failed(IEnumerable<Error> errors) => new(errors);
    
    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failed(error);
    public static implicit operator Result<T>(List<Error> errors) => Failed(errors);
}
