using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class ClassAssistant
{
    public int Id { get; set; }
    public int CourseClassId { get; set; }
    public CourseClass? CourseClass { get; set; }
    [Required]
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
}

public class Assignment
{
    public int Id { get; set; }
    public int CourseClassId { get; set; }
    public CourseClass? CourseClass { get; set; }
    [Required, MaxLength(200)]
    public string Title { get; set; } = "";
    [MaxLength(2000)]
    public string Details { get; set; } = "";
    public DateTime DueAt { get; set; }
    public bool AllowLate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<AssignmentSubmission> Submissions { get; set; } = new List<AssignmentSubmission>();
}

public class AssignmentSubmission
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public Assignment? Assignment { get; set; }
    [Required]
    public string StudentId { get; set; } = "";
    public ApplicationUser? Student { get; set; }
    [MaxLength(200)]
    public string FileName { get; set; } = "";
    [MaxLength(260)]
    public string StoredPath { get; set; } = "";
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsLate { get; set; }
}

public class AttendanceMark
{
    public int Id { get; set; }
    public int CourseClassId { get; set; }
    [Required]
    public string StudentId { get; set; } = "";
    public DateTime Day { get; set; }
    public bool Present { get; set; }
}

public class AnnouncementComment
{
    public int Id { get; set; }
    public int AnnouncementId { get; set; }
    public Announcement? Announcement { get; set; }
    [Required]
    public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }
    [Required, MaxLength(1000)]
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AnnouncementRead
{
    public int Id { get; set; }
    public int AnnouncementId { get; set; }
    [Required]
    public string UserId { get; set; } = "";
    public DateTime ReadAt { get; set; } = DateTime.UtcNow;
}

public class Quiz
{
    public int Id { get; set; }
    public int CourseClassId { get; set; }
    [Required, MaxLength(200)]
    public string Title { get; set; } = "";
    public DateTime DueAt { get; set; }
    public bool ScoresVisible { get; set; }
    public ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
}

public class QuizQuestion
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }
    [Required, MaxLength(500)]
    public string Prompt { get; set; } = "";
    [MaxLength(200)] public string OptionA { get; set; } = "";
    [MaxLength(200)] public string OptionB { get; set; } = "";
    [MaxLength(200)] public string OptionC { get; set; } = "";
    [MaxLength(200)] public string OptionD { get; set; } = "";
    public int CorrectIndex { get; set; }
}

public class QuizAttempt
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    [Required]
    public string StudentId { get; set; } = "";
    public int Score { get; set; }
    public int Total { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}

public class ChatMessage
{
    public int Id { get; set; }
    public int CourseClassId { get; set; }
    [Required]
    public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }
    [Required, MaxLength(1000)]
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class CampusNotice
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string Title { get; set; } = "";
    [Required, MaxLength(2000)]
    public string Body { get; set; } = "";
    [Required]
    public string AuthorId { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ActivityLog
{
    public int Id { get; set; }
    [MaxLength(450)]
    public string UserId { get; set; } = "";
    [MaxLength(80)]
    public string Action { get; set; } = "";
    [MaxLength(300)]
    public string Detail { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
