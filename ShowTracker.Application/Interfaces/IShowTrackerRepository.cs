using ShowTracker.Domain.Entities;

namespace ShowTracker.Application.Interfaces;

public interface IShowTrackerRepository
{
    Task<List<Show>> GetShowsByDayAsync(DayOfWeek day);

    Task<List<Show>> GetAllShowsAsync();

    Task<Show?> GetByIdAsync(Guid id);

    Task AddAsync(Show show);

    Task UpdateAsync(Show show);

    Task DeleteAsync(Guid id);
}
