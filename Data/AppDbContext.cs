using FilmLogAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmLogAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<WatchlistItem> Watchlist { get; set; }
        public DbSet<WatchedItem> WatchedList { get; set; }
    }
}
