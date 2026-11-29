using Microsoft.EntityFrameworkCore;
using WatchListNetflix.Data;
using WatchListNetflix.Interfaces;
using WatchListNetflix.Models;

namespace WatchListNetflix.Repositories;

public class WatchListRepository(AppDbContext context) : IWatchListRepository
{
    public async Task<IEnumerable<WatchList>> GetAllByUserIdAsync(string userId)
    {
        return await context.WatchLists.AsNoTracking().Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedDate).ToListAsync();
    }

    public async Task<WatchList?> GetByIdAsync(int id)
    {
        return await context.WatchLists.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<WatchList?> GetByIdAndUserIdAsync(int id, string userId)
    {
        return await context.WatchLists.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    }

    public async Task AddAsync(WatchList watchList)
    {
        await context.WatchLists.AddAsync(watchList);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(WatchList watchList)
    {
        context.WatchLists.Update(watchList);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(WatchList watchList)
    {
        context.WatchLists.Remove(watchList);
        await context.SaveChangesAsync();
    }
}
