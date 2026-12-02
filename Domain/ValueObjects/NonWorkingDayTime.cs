namespace Domain.ValueObjects;

public sealed record NonWorkingDayTime
{
    public DateTime StartDateTime { get; }
    public DateTime EndDateTime { get; }
    
    private NonWorkingDayTime(DateTime startDateTime, DateTime endDateTime)
    {
        StartDateTime = startDateTime;
        EndDateTime = endDateTime;
    }
    
    public static Result<NonWorkingDayTime> Create(DateTime startDateTime, DateTime endDateTime)
    {
        if (startDateTime > endDateTime)
            return Result<NonWorkingDayTime>.Failed(Error.Validation("Start date cannot be bigger than end date"));

        return Result<NonWorkingDayTime>.Success(new NonWorkingDayTime(startDateTime, endDateTime));
    }
}
