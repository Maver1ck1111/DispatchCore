namespace Domain.ValueObjects;

public sealed record WorkingHours(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime)
{
    public static Result<WorkingHours> Create(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        if (startTime > endTime) 
            return Result<WorkingHours>.Failed(Error.Validation("Start time can not be less than end time"));

        return Result<WorkingHours>.Success(new WorkingHours(dayOfWeek, startTime, endTime));
    }
};
