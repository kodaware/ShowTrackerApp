using ShowTracker.Application.Interfaces;
using ShowTracker.Domain.Entities;
using ShowTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ShowTracker.Infrastructure.Repositories;

public class ShowTrackerRepository : IShowTrackerRepository
{
    private readonly AppDbContext _context;

    public ShowTrackerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Show>> GetShowsByDayAsync(DayOfWeek day)
    {
        return await _context.Shows
            .Where(x => x.IsActive && x.AirDay == day)
            .OrderBy(x => x.AirTime)
            .ToListAsync();
    }

    public async Task<List<Show>> GetAllShowsAsync()
    {
        return await _context.Shows
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<Show?> GetByIdAsync(Guid id)
    {
        return await _context.Shows.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(Show show)
    {
        _context.Shows.Add(show);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Show show)
    {
        _context.Shows.Update(show);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var show = await GetByIdAsync(id);

        if (show != null)
        {
            _context.Shows.Remove(show);
            await _context.SaveChangesAsync();
        }
    }
}
