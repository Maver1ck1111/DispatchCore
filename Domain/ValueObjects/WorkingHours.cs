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
        if (startTime > endTime) 
            return Result<WorkingHours>.Failed(Error.Validation("Start time can not be less than end time"));

        return Result<WorkingHours>.Success(new WorkingHours(dayOfWeek, startTime, endTime));
    }
};
