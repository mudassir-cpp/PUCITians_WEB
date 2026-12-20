using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public bool RememberEmail { get; set; }
}

public class ProfileViewModel
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string RollNumber { get; set; } = "";
    public string Role { get; set; } = "";
}

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = "";
}

public class ForgotPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";
}

public class ResetPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Token { get; set; } = "";

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class ActivityItem
{
    public string Who { get; set; } = "";
    public string Action { get; set; } = "";
    public string Detail { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class RegisterViewModel
{
    [Required]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    public string? RollNumber { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required]
    public string Role { get; set; } = "Student";
}

public class LandingViewModel
{
    public List<string> Features { get; set; } = new();
}

public class ClassListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string InviteCode { get; set; } = "";
    public string TeacherName { get; set; } = "";
    public string Cohort { get; set; } = "";
    public bool IsArchived { get; set; }
}

public class WikiListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Status { get; set; } = "";
    public string Body { get; set; } = "";
}

public class TodoItem
{
    public int ClassId { get; set; }
    public string ClassTitle { get; set; } = "";
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? DueAt { get; set; }
    public bool Overdue { get; set; }
    public string Kind { get; set; } = "Announcement";
}

public class StudentHomeViewModel
{
    public string Name { get; set; } = "";
    public List<ClassListItem> Classes { get; set; } = new();
    public List<string> Marks { get; set; } = new();
    public List<WikiListItem> Wiki { get; set; } = new();
    public List<string> Announcements { get; set; } = new();
    public string InviteCode { get; set; } = "";
    public string WikiTitle { get; set; } = "";
    public string WikiBody { get; set; } = "";
    public int LastClassId { get; set; }
    public List<WikiListItem> ApprovedWiki { get; set; } = new();
    public int Page { get; set; } = 1;
    public int PageCount { get; set; } = 1;
    public int TotalClasses { get; set; }
    public List<CampusNoticeItem> Notices { get; set; } = new();
}

public class TeacherHomeViewModel
{
    public string Name { get; set; } = "";
    public List<ClassListItem> Classes { get; set; } = new();
    public List<string> Marksheet { get; set; } = new();
    public int SelectedClassId { get; set; }
    public string AnnouncementTitle { get; set; } = "";
    public string AnnouncementBody { get; set; } = "";
    public int Page { get; set; } = 1;
    public int PageCount { get; set; } = 1;
    public int TotalClasses { get; set; }
    public List<CampusNoticeItem> Notices { get; set; } = new();
}

public class AdminHomeViewModel
{
    public string Name { get; set; } = "";
    public List<ClassListItem> Classes { get; set; } = new();
    public List<WikiListItem> PendingPosts { get; set; } = new();
    public string NewClassTitle { get; set; } = "";
    public string TeacherEmail { get; set; } = "";
    public CampusCounts Counts { get; set; } = new();
    public List<ClassEnrollmentRow> ClassSizes { get; set; } = new();
    public bool StatsFromCache { get; set; }
    public List<UserListItem> Users { get; set; } = new();
    public int Page { get; set; } = 1;
    public int PageCount { get; set; } = 1;
    public int TotalClasses { get; set; }
    public List<CampusNoticeItem> Notices { get; set; } = new();
}

public class CampusNoticeItem
{
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class PagerModel
{
    public int Page { get; set; }
    public int PageCount { get; set; }
    public string Action { get; set; } = "Index";
    public string Controller { get; set; } = "";
}

public class CampusCounts
{
    public int Classes { get; set; }
    public int Enrollments { get; set; }
    public int PendingWiki { get; set; }
    public int Users { get; set; }
}

public class ClassEnrollmentRow
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Students { get; set; }
}

public class UserListItem
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}

public class ClassPageViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string InviteCode { get; set; } = "";
    public string Instructor { get; set; } = "";
    public string Role { get; set; } = "";
    public List<AnnouncementItem> Announcements { get; set; } = new();
    public List<MaterialItem> Materials { get; set; } = new();
    public List<MarkColumnItem> Columns { get; set; } = new();
    public List<StudentMarkRow> Rows { get; set; } = new();
    public List<VisibleMarkItem> VisibleMarks { get; set; } = new();
    public List<AssignmentItem> Assignments { get; set; } = new();
    public List<AttendanceItem> Attendance { get; set; } = new();
    public List<QuizItem> Quizzes { get; set; } = new();
    public List<ChatItem> Chat { get; set; } = new();
    public List<string> Assistants { get; set; } = new();
    public decimal? GradeTotal { get; set; }
    public int GradeCount { get; set; }
    public bool CanTeach { get; set; }
    public string MaterialTitle { get; set; } = "";
    public string MaterialUrl { get; set; } = "";
    public string MaterialKind { get; set; } = "Slides";
    public string ColumnName { get; set; } = "";
}

public class AnnouncementItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public bool IsPinned { get; set; }
    public int ReadCount { get; set; }
    public List<CommentItem> Comments { get; set; } = new();
}

public class CommentItem
{
    public string Author { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class AssignmentItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Details { get; set; } = "";
    public DateTime DueAt { get; set; }
    public bool AllowLate { get; set; }
    public bool Closed { get; set; }
    public string? MyFile { get; set; }
    public bool MyLate { get; set; }
    public List<SubmissionItem> Submissions { get; set; } = new();
}

public class SubmissionItem
{
    public int Id { get; set; }
    public string Student { get; set; } = "";
    public string FileName { get; set; } = "";
    public DateTime SubmittedAt { get; set; }
    public bool IsLate { get; set; }
}

public class AttendanceItem
{
    public DateTime Day { get; set; }
    public bool Present { get; set; }
    public string Student { get; set; } = "";
    public string StudentId { get; set; } = "";
}

public class QuizItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime DueAt { get; set; }
    public bool ScoresVisible { get; set; }
    public bool Submitted { get; set; }
    public int? MyScore { get; set; }
    public int? MyTotal { get; set; }
    public List<QuizQuestionItem> Questions { get; set; } = new();
}

public class QuizQuestionItem
{
    public int Id { get; set; }
    public string Prompt { get; set; } = "";
    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";
}

public class ChatItem
{
    public string Author { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class SearchHit
{
    public string Kind { get; set; } = "";
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Url { get; set; } = "";
}

public class DayClassItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string MeetTime { get; set; } = "";
    public string Teacher { get; set; } = "";
}

public class CalendarItem
{
    public DateTime Day { get; set; }
    public string Title { get; set; } = "";
    public string ClassTitle { get; set; } = "";
    public string Kind { get; set; } = "";
}

public class MaterialItem
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public string Kind { get; set; } = "";
}

public class RepoBrowseViewModel
{
    public string Path { get; set; } = "";
    public string Repo { get; set; } = "";
    public string Query { get; set; } = "";
    public List<RepoEntry> Folders { get; set; } = new();
    public List<RepoEntry> Files { get; set; } = new();
}

public class RepoCatalog
{
    public string Repo { get; set; } = "";
    public Dictionary<string, string> Titles { get; set; } = new();
    public List<RepoEntry> Entries { get; set; } = new();
}

public class RepoEntry
{
    public string Path { get; set; } = "";
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Parent { get; set; } = "";
    public string Url { get; set; } = "";
}

public class MarkColumnItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool VisibleToStudents { get; set; }
}

public class StudentMarkRow
{
    public string StudentId { get; set; } = "";
    public string Name { get; set; } = "";
    public string RollNumber { get; set; } = "";
    public Dictionary<int, decimal?> Scores { get; set; } = new();
}

public class VisibleMarkItem
{
    public string Column { get; set; } = "";
    public decimal? Score { get; set; }
}
