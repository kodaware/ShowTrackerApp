using ShowTracker.Application.Interfaces;
using ShowTracker.Domain.Entities;

namespace ShowTracker.Application.BackgroundServices;

public class NewSeasonStartupService
{
    private IShowTrackerAzureRepository _showTrackerAzureRepository;

    public NewSeasonStartupService(IShowTrackerAzureRepository showTrackerAzureRepository)
    {
        _showTrackerAzureRepository = showTrackerAzureRepository;
    }

    // This method checks for new seasons of shows and updates their active status accordingly.
    public async Task CheckForNewSeasonAsync()
    {
        List<Show> shows = new();
        shows = await _showTrackerAzureRepository.GetAllInactiveShowsAsync();
        foreach (var show in shows)
        {
            if (!show.IsActive && (show.SeasonStartDate != DateOnly.MinValue) && (DateOnly.FromDateTime(DateTime.Now) >= show.SeasonStartDate))
            {
                show.IsActive = true;
                await _showTrackerAzureRepository.UpdateAsync(show);
            }
        }
    }
}
