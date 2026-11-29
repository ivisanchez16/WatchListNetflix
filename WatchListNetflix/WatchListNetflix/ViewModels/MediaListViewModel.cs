using WatchListNetflix.Models;

namespace WatchListNetflix.ViewModels;

public class MediaListViewModel
{
    public IEnumerable<Media> Media { get; set; } = [];

    public IEnumerable<WatchList> WatchLists { get; set; } = [];
}
