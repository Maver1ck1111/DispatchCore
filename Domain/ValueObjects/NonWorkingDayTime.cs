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
        return new ValidationBuilder()
            .NotBigger(startDateTime, "start time", endDateTime, "end time")
            .ToResult(() => new NonWorkingDayTime(startDateTime, endDateTime));
    }
}
