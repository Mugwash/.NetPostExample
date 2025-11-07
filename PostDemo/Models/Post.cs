using System.ComponentModel.DataAnnotations;

namespace PostDemo.Models
{
    /// <summary>
    /// MODEL: Represents a blog post with Title and Content
    /// This is the "M" in MVC - defines the data structure
    /// </summary>
    public class Post
    {
        // Optional ID - external posts from API have positive IDs
        // Local posts get negative IDs to differentiate them
        public int? Id { get; set; }

        // Data Annotations provide validation rules
        // [Required] means this field must have a value
        // [StringLength] limits the maximum length
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // Content is required but no length limit
        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
