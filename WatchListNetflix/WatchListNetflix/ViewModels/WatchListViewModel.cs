using System.ComponentModel.DataAnnotations;
using WatchListNetflix.Models;

namespace WatchListNetflix.ViewModels;

public class WatchListViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is mandatory")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot be longer than 100 characters")]
    public string? Description { get; set; }

    public DateTime CreatedDate { get; set; }

    public IEnumerable<WatchListItem> Items { get; set; } = [];
}
