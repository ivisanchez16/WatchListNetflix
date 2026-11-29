using WatchListNetflix.Models;

namespace WatchListNetflix.ViewModels;

public class MediaViewModel
{
    public Media Media { get; set; } = null!;

    public IEnumerable<WatchList> WatchLists { get; set; } = [];
}
