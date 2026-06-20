using ShowTracker.Domain.Entities;

namespace ShowTracker.Application.Interfaces;

public interface IShowTrackerAzureRepository
{
    Task<List<Show>> GetShowsByDayAsync(DayOfWeek day);

    Task<List<Show>> GetAllShowsAsync();

    Task<List<Show>> GetAllInactiveShowsAsync();

    Task<Show?> GetByIdAsync(Guid id);

    Task AddAsync(Show show);

    Task UpdateAsync(Show show);

    Task DeleteAsync(Guid id);
}
