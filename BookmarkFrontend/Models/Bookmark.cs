using System.ComponentModel.DataAnnotations;



namespace BookmarkFrontend.Models
{
    /// <summary>
    /// Represents a bookmark item in the frontend.
    /// </summary>
    public class Bookmark
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "The URL is required.")]
        [StringLength(500, ErrorMessage = "The URL cannot be longer than 500 characters.")]
        public string Url { get; set; }
        public DateTime Created { get; set; }
         [StringLength(200, ErrorMessage = "The title cannot be longer than 200 characters.")]
        public string? Title { get; set; }
        [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters.")]
        public string? Description { get; set; }
    }
}
