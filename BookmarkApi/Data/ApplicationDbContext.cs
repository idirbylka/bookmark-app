using Microsoft.EntityFrameworkCore;
using BookmarkApi.Models;

namespace BookmarkApi.Data
{
    /// <summary>
    /// Entity Framework database context for the Bookmark API.
    /// </summary>
    public class ApplicationDbContext :DbContext
    {
        /// <summary>
        /// Initializes the DbContext with configuration options.
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        /// <summary>
        /// Represents the Bookmarks table in the database.
        /// </summary>
        public DbSet<Bookmark> Bookmarks { get; set; }
    }
}