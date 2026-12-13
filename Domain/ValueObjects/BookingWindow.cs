namespace Domain.ValueObjects;

public sealed record BookingWindow
{
    public TimeSpan MaxAdvancedTime { get; }
    public TimeSpan MinAdvancedTime { get; }
    private BookingWindow(TimeSpan minAdvancedTime, TimeSpan maxAdvancedTime)
    {
        MaxAdvancedTime = maxAdvancedTime;
        MinAdvancedTime = minAdvancedTime;
    }

    public static Result<BookingWindow> Create(TimeSpan minAdvancedTime, TimeSpan maxAdvancedTime)
    {
        return new ValidationBuilder()
            .Ensure(minAdvancedTime > TimeSpan.Zero, "Min advanced time cannot be less or equal zero")
            .Ensure(maxAdvancedTime > TimeSpan.Zero, "Min advanced time cannot be less or equal zero")
            .NotBigger(minAdvancedTime, nameof(minAdvancedTime), maxAdvancedTime, nameof(maxAdvancedTime))
            .ToResult(() => new BookingWindow(minAdvancedTime, maxAdvancedTime));
    }
}
