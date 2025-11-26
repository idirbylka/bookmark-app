using System.ComponentModel.DataAnnotations;

namespace BookmarkApi.Models
{
    /// <summary>
    /// Represents a saved bookmark entry.
    /// </summary>
    public class Bookmark
    {
        public int Id { get; set;}
        [Required(ErrorMessage = "The URL is required.")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string Url { get; set;} = string.Empty;
        public DateTime Created { get; set;} = DateTime.UtcNow;

        /// <summary>
        /// Optional title shown in the UI.
        /// </summary>
        [StringLength(200, ErrorMessage = "The title cannot be longer than 200 characters.")]
        public string? Title { get; set;}

        /// <summary>
        /// Optional description shown in the UI.
        /// </summary>
        [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters.")]
        public string? Description { get; set;}
    }
}