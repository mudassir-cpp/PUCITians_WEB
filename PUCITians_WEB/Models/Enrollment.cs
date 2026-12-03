using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class Enrollment
{
    public int Id { get; set; }

    public int CourseClassId { get; set; }
    public CourseClass? CourseClass { get; set; }

    [Required]
    public string StudentId { get; set; } = "";

    public ApplicationUser? Student { get; set; }

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
