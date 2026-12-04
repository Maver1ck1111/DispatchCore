namespace Domain.ValueObjects;

public sealed record WorkingSchedule
{
    public DayOfWeek DayOfWeek { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }
    
    private WorkingSchedule(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }
    
    public static Result<WorkingSchedule> Create(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        return new ValidationBuilder()
            .NotBigger(startTime, "start time", endTime, "end time")
            .Ensure(startTime != endTime, "Time cannot be same")
            .ToResult(() => new WorkingSchedule(dayOfWeek, startTime, endTime));
    }
};
