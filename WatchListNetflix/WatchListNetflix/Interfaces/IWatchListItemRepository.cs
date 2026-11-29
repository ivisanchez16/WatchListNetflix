using WatchListNetflix.Models;

namespace WatchListNetflix.Interfaces;

public interface IWatchListItemRepository
{
    Task<IEnumerable<WatchListItem>> GetAllByWatchListIdAsync(int watchListId);

    Task<IEnumerable<int>> GetWatchListIdsByMediaIdAndUserIdAsync(int mediaId, string userId);

    Task<bool> ExistsAsync(int watchListId, int mediaId);

    Task AddAsync(WatchListItem item);

    Task DeleteAsync(WatchListItem item);
}
