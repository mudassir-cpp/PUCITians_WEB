using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class CourseClass
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required, MaxLength(32)]
    public string InviteCode { get; set; } = "";

    [Required]
    public string TeacherId { get; set; } = "";

    public ApplicationUser? Teacher { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
}
