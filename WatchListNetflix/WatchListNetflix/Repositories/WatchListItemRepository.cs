using Microsoft.EntityFrameworkCore;
using WatchListNetflix.Data;
using WatchListNetflix.Interfaces;
using WatchListNetflix.Models;

namespace WatchListNetflix.Repositories;

public class WatchListItemRepository(AppDbContext context) : IWatchListItemRepository
{
    public async Task<IEnumerable<WatchListItem>> GetAllByWatchListIdAsync(int watchListId)
    {
        return await context.WatchListItems.AsNoTracking().Include(x => x.Media).Where(x => x.WatchListId == watchListId).OrderByDescending(x => x.AddedDate).ToListAsync();
    }

    public async Task<IEnumerable<int>> GetWatchListIdsByMediaIdAndUserIdAsync(int mediaId, string userId)
    {
        return await context.WatchListItems.AsNoTracking().Where(x => x.MediaId == mediaId && x.WatchList.UserId == userId).Select(x => x.WatchListId).ToListAsync();
    }

    public async Task<bool> ExistsAsync(int watchListId, int mediaId)
    {
        return await context.WatchListItems.AnyAsync(x => x.WatchListId == watchListId && x.MediaId == mediaId);
    }

    public async Task AddAsync(WatchListItem item)
    {
        await context.WatchListItems.AddAsync(item);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(WatchListItem item)
    {
        context.WatchListItems.Remove(item);
        await context.SaveChangesAsync();
    }
}
