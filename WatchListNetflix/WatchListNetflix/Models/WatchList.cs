using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WatchListNetflix.Models;

public class WatchList
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedDate { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual AppUser User { get; set; }

    public virtual ICollection<WatchListItem> WatchListItems { get; set; } = [];
}
