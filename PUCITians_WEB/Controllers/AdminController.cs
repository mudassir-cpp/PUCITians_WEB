using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRepository<CourseClass> _classes;
    private readonly IRepository<WikiPost> _wiki;
    private readonly NotificationService _notifications;
    private readonly IMemoryCache _cache;

    public AdminController(
        UserManager<ApplicationUser> userManager,
        IRepository<CourseClass> classes,
        IRepository<WikiPost> wiki,
        NotificationService notifications,
        IMemoryCache cache)
    {
        _userManager = userManager;
        _classes = classes;
        _wiki = wiki;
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
    public async Task<IActionResult> CreateClass(string newClassTitle, string teacherEmail)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (string.IsNullOrWhiteSpace(newClassTitle))
        {
            TempData["Error"] = "Class title is required.";
            return RedirectToAction(nameof(Index));
        }

        teacherEmail = string.IsNullOrWhiteSpace(teacherEmail) ? "teacher@pucit.edu.pk" : teacherEmail.Trim();
        var teacher = await _userManager.FindByEmailAsync(teacherEmail);
        if (teacher == null || !await _userManager.IsInRoleAsync(teacher, "Teacher"))
        {
            TempData["Error"] = "Teacher email not found or not a Teacher.";
            return RedirectToAction(nameof(Index));
        }

        var invite = GenerateInviteCode(newClassTitle);
        await _classes.AddAsync(new CourseClass
        {
            Title = newClassTitle.Trim(),
            InviteCode = invite,
            TeacherId = teacher.Id,
            CreatedAt = DateTime.UtcNow
        });
        await _classes.SaveChangesAsync();

        _cache.Remove(CacheKeys.ClassesAll);
        TempData["Success"] = $"Created class with invite code {invite}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveWiki(int id)
    {
        return await ReviewWiki(id, WikiStatus.Approved);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectWiki(int id)
    {
        return await ReviewWiki(id, WikiStatus.Rejected);
    }

    private async Task<IActionResult> ReviewWiki(int id, WikiStatus status)
    {
        var post = await _wiki.GetByIdAsync(id);
        if (post == null)
        {
            TempData["Error"] = "Wiki post not found.";
            return RedirectToAction(nameof(Index));
        }

        post.Status = status;
        post.ReviewedAt = DateTime.UtcNow;
        _wiki.Update(post);
        await _wiki.SaveChangesAsync();

        _cache.Remove(CacheKeys.WikiPending);

        var verb = status == WikiStatus.Approved ? "approved" : "rejected";
        await _notifications.NotifyAsync(
            post.AuthorId,
            $"Your wiki post \"{post.Title}\" was {verb}.",
            "/Student");

        TempData["Success"] = $"Wiki post {verb}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminHomeViewModel> BuildHomeAsync(ApplicationUser user)
    {
        var classes = await _cache.GetOrCreateAsync(CacheKeys.ClassesAll, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _classes.GetAllAsync();
        }) ?? [];

        var pending = await _cache.GetOrCreateAsync(CacheKeys.WikiPending, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
            return await _wiki.FindAsync(w => w.Status == WikiStatus.Pending);
        }) ?? [];

        return new AdminHomeViewModel
        {
            Name = HttpContext.Session.GetString("FullName")
                ?? user.FullName
                ?? User.Identity?.Name
                ?? "Admin",
            Classes = classes.Select(c => new ClassListItem
            {
                Id = c.Id,
                Title = c.Title,
                InviteCode = c.InviteCode
            }).ToList(),
            PendingPosts = pending.Select(w => new WikiListItem
            {
                Id = w.Id,
                Title = w.Title,
                Status = w.Status.ToString()
            }).ToList(),
            TeacherEmail = "teacher@pucit.edu.pk"
        };
    }

    private static string GenerateInviteCode(string title)
    {
        var prefix = new string(title.Where(char.IsLetterOrDigit).Take(3).ToArray()).ToUpperInvariant();
        if (prefix.Length < 3)
            prefix = "CLS";
        return $"{prefix}{Random.Shared.Next(1000, 9999)}";
    }
}
