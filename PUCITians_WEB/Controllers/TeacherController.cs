using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Roles = "Teacher")]
public class TeacherController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRepository<CourseClass> _classes;
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IRepository<Announcement> _announcements;
    private readonly NotificationService _notifications;
    private readonly IMemoryCache _cache;

    public TeacherController(
        UserManager<ApplicationUser> userManager,
        IRepository<CourseClass> classes,
        IRepository<Enrollment> enrollments,
        IRepository<Announcement> announcements,
        NotificationService notifications,
        IMemoryCache cache)
    {
        _userManager = userManager;
        _classes = classes;
        _enrollments = enrollments;
        _announcements = announcements;
        _notifications = notifications;
        _cache = cache;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        return View(await BuildHomeAsync(user));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Announce(int selectedClassId, string announcementTitle, string announcementBody)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (string.IsNullOrWhiteSpace(announcementTitle) || string.IsNullOrWhiteSpace(announcementBody))
        {
            TempData["Error"] = "Announcement title and body are required.";
            return RedirectToAction(nameof(Index));
        }

        var course = await _classes.GetByIdAsync(selectedClassId);
        if (course == null || course.TeacherId != user.Id)
        {
            TempData["Error"] = "Pick one of your classes.";
            return RedirectToAction(nameof(Index));
        }

        await _announcements.AddAsync(new Announcement
        {
            CourseClassId = course.Id,
            AuthorId = user.Id,
            Title = announcementTitle.Trim(),
            Body = announcementBody.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        await _announcements.SaveChangesAsync();

        var enrollments = await _enrollments.FindAsync(e => e.CourseClassId == course.Id);
        await _notifications.NotifyManyAsync(
            enrollments.Select(e => e.StudentId),
            $"New announcement in {course.Title}: {announcementTitle.Trim()}",
            "/Student");

        _cache.Remove(CacheKeys.ClassesAll);
        TempData["Success"] = "Announcement posted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<TeacherHomeViewModel> BuildHomeAsync(ApplicationUser user)
    {
        var myClasses = await _classes.FindAsync(c => c.TeacherId == user.Id);

        return new TeacherHomeViewModel
        {
            Name = HttpContext.Session.GetString("FullName")
                ?? user.FullName
                ?? User.Identity?.Name
                ?? "Teacher",
            Classes = myClasses.Select(c => new ClassListItem
            {
                Id = c.Id,
                Title = c.Title,
                InviteCode = c.InviteCode
            }).ToList(),
            Marksheet =
            [
                "Lab attendance - Visible to students",
                "Quiz raw scores - Hidden",
                "Commented marks - Visible"
            ],
            SelectedClassId = myClasses.FirstOrDefault()?.Id ?? 0
        };
    }
}
