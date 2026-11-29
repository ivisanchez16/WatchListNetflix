using System.ComponentModel.DataAnnotations;
using WatchListNetflix.Enums;

namespace WatchListNetflix.Models;

public class Media
{
    public int Id { get; set; }

    public MediaType Type { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public int ReleaseYear { get; set; }

    public Category Category { get; set; }

    [MaxLength(500)]
    public string? Poster { get; set; }

    public ICollection<WatchListItem> WatchListItems { get; set; } = [];
}
