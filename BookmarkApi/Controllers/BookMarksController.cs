using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookmarkApi.Data;
using BookmarkApi.Models;
using System.ComponentModel;

namespace BookmarkApi.Controllers
{
    /// <summary>
    /// Handles CRUD operations for bookmark entries.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BookmarksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Injects the database context for data access.
        /// </summary>
        public BookmarksController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Returns all bookmarks.
        /// </summary>  
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bookmark>>> GetBookmarks()
        {
            return await _context.Bookmarks.ToListAsync();
        }

        /// <summary>
        /// Returns a single bookmark by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Bookmark>> GetBookmark(int id)
        {

            var bookmark = await _context.Bookmarks.FindAsync(id);

            if (bookmark == null)
                return NotFound();
            

            return bookmark;
        }

        /// <summary>
        /// Creates a new bookmark.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Bookmark>> CreateBookmark(Bookmark bookmark)
        {
            _context.Bookmarks.Add(bookmark);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBookmark), new { id = bookmark.Id }, bookmark);
        }

        /// <summary>
        /// Updates an existing bookmark.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBookmark(int id, Bookmark updatedBookmark)
        {
            if (id !=  updatedBookmark.Id)
                return BadRequest("ID mismatch");

            var bookmark = await _context.Bookmarks.FindAsync(id);

            if (bookmark == null)
                return NotFound();

            bookmark.Url = updatedBookmark.Url;
            bookmark.Title = updatedBookmark.Title;
            bookmark.Description = updatedBookmark.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes a bookmark by ID.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookmark(int id)
        {
            var bookmark = await _context.Bookmarks.FindAsync(id);

            if (bookmark == null)
                return NotFound();

            _context.Bookmarks.Remove(bookmark);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
    

}