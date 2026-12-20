using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class CourseClass
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required, MaxLength(32)]
    public string InviteCode { get; set; } = "";

    [MaxLength(8)]
    public string Program { get; set; } = "";

    public int Batch { get; set; }

    [MaxLength(1)]
    public string Section { get; set; } = "";

    [Required]
    public string TeacherId { get; set; } = "";

    public ApplicationUser? Teacher { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsArchived { get; set; }

    public int MeetDay { get; set; }

    [MaxLength(8)]
    public string MeetTime { get; set; } = "";

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    public ICollection<Material> Materials { get; set; } = new List<Material>();
    public ICollection<MarkColumn> MarkColumns { get; set; } = new List<MarkColumn>();
}
