using Microsoft.EntityFrameworkCore;
using WatchListNetflix.Data;
using WatchListNetflix.Enums;
using WatchListNetflix.Interfaces;
using WatchListNetflix.Models;

namespace WatchListNetflix.Repositories;

public class MediaRepository(AppDbContext context) : IMediaRepository
{
    public async Task<IEnumerable<Media>> GetAllAsync()
    {
        return await context.Media.AsNoTracking().OrderBy(x => x.Title).ToListAsync();
    }

    public async Task<IEnumerable<Media>> GetAllByTypeAsync(int type)
    {
        return await context.Media.AsNoTracking().Where(x => x.Type == (MediaType)type).OrderBy(x => x.Title).ToListAsync();
    }

    public async Task<Media?> GetByIdAsync(int id)
    {
        return await context.Media.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }
}
