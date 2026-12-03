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
}

public class WikiListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Status { get; set; } = "";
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
}

public class TeacherHomeViewModel
{
    public string Name { get; set; } = "";
    public List<ClassListItem> Classes { get; set; } = new();
    public List<string> Marksheet { get; set; } = new();
    public int SelectedClassId { get; set; }
    public string AnnouncementTitle { get; set; } = "";
    public string AnnouncementBody { get; set; } = "";
}

public class AdminHomeViewModel
{
    public string Name { get; set; } = "";
    public List<ClassListItem> Classes { get; set; } = new();
    public List<WikiListItem> PendingPosts { get; set; } = new();
    public string NewClassTitle { get; set; } = "";
    public string TeacherEmail { get; set; } = "";
}
