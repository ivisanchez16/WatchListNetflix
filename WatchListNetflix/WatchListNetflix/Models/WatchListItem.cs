namespace WatchListNetflix.Models;

public class WatchListItem
{
    public int Id { get; set; }
    public int WatchListId { get; set; }
    public int MediaId { get; set; }
    public DateTime AddedDate { get; set; }

    public virtual Media Media { get; set; }
    public virtual WatchList WatchList { get; set; }
}
