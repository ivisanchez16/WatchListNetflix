using WatchListNetflix.Models;

namespace WatchListNetflix.Interfaces;

public interface IWatchListRepository
{
    Task<IEnumerable<WatchList>> GetAllByUserIdAsync(string userId);

    Task<WatchList?> GetByIdAsync(int id);

    Task<WatchList?> GetByIdAndUserIdAsync(int id, string userId);

    Task AddAsync(WatchList watchList);

    Task UpdateAsync(WatchList watchList);

    Task DeleteAsync(WatchList watchList);
}
