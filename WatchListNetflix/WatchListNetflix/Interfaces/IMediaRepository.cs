using WatchListNetflix.Models;

namespace WatchListNetflix.Interfaces;

public interface IMediaRepository
{
    Task<IEnumerable<Media>> GetAllAsync();

    Task<IEnumerable<Media>> GetAllByTypeAsync(int type);

    Task<Media?> GetByIdAsync(int id);
}
