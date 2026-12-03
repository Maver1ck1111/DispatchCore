namespace Domain.ValueObjects;

public sealed record WorkingHours
{
    public DayOfWeek DayOfWeek { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }
    
    private WorkingHours(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }
    
    public static Result<WorkingHours> Create(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        return new ValidationBuilder()
            .NotBigger(startTime, "start time", endTime, "end time")
            .Ensure(startTime != endTime, "Time cannot be same")
            .ToResult(() => new WorkingHours(dayOfWeek, startTime, endTime));
    }
};
