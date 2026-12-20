using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class Announcement
{
    public int Id { get; set; }

    public int CourseClassId { get; set; }
    public CourseClass? CourseClass { get; set; }

    [Required]
    public string AuthorId { get; set; } = "";

    public ApplicationUser? Author { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required, MaxLength(2000)]
    public string Body { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsPinned { get; set; }
}
