using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchListNetflix.Models;

namespace WatchListNetflix.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public virtual DbSet<Media> Media { get; set; }
    public virtual DbSet<WatchList> WatchLists { get; set; }
    public virtual DbSet<WatchListItem> WatchListItems { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
