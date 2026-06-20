namespace ShowTracker.Domain.Entities;

public class Show
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public TimeOnly AirTime { get; set; }

    public string StreamingService { get; set; } = string.Empty;

    public DateOnly SeasonStartDate { get; set; }

    public string? PosterImagePath { get; set; }

    public bool IsActive { get; set; }

    public DayOfWeek AirDay { get; set; }
}
