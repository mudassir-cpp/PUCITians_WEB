using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRepository<CourseClass> _classes;
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IRepository<Announcement> _announcements;
    private readonly IRepository<WikiPost> _wiki;
    private readonly IMemoryCache _cache;

    public StudentController(
        UserManager<ApplicationUser> userManager,
        IRepository<CourseClass> classes,
        IRepository<Enrollment> enrollments,
        IRepository<Announcement> announcements,
        IRepository<WikiPost> wiki,
        IMemoryCache cache)
    {
        _userManager = userManager;
        _classes = classes;
        _enrollments = enrollments;
        _announcements = announcements;
        _wiki = wiki;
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
    public async Task<IActionResult> Join(string inviteCode)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        inviteCode = (inviteCode ?? "").Trim().ToUpperInvariant();
        HttpContext.Session.SetString("LastInviteCode", inviteCode);

        if (string.IsNullOrWhiteSpace(inviteCode))
        {
            TempData["Error"] = "Enter an invite code.";
            return RedirectToAction(nameof(Index));
        }

        var matches = await _classes.FindAsync(c => c.InviteCode == inviteCode);
        var course = matches.FirstOrDefault();
        if (course == null)
        {
            TempData["Error"] = "No class found for that invite code.";
            return RedirectToAction(nameof(Index));
        }

        var existing = await _enrollments.FindAsync(e => e.CourseClassId == course.Id && e.StudentId == user.Id);
        if (existing.Count > 0)
        {
            TempData["Error"] = "You are already in that class.";
            return RedirectToAction(nameof(Index));
        }

        await _enrollments.AddAsync(new Enrollment
        {
            CourseClassId = course.Id,
            StudentId = user.Id,
            JoinedAt = DateTime.UtcNow
        });
        await _enrollments.SaveChangesAsync();

        TempData["Success"] = $"Joined {course.Title}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitWiki(string wikiTitle, string wikiBody)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (string.IsNullOrWhiteSpace(wikiTitle) || string.IsNullOrWhiteSpace(wikiBody))
        {
            TempData["Error"] = "Wiki title and body are required.";
            return RedirectToAction(nameof(Index));
        }

        await _wiki.AddAsync(new WikiPost
        {
            Title = wikiTitle.Trim(),
            Body = wikiBody.Trim(),
            AuthorId = user.Id,
            Status = WikiStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });
        await _wiki.SaveChangesAsync();
        _cache.Remove(CacheKeys.WikiPending);

        TempData["Success"] = "Wiki draft submitted for approval.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<StudentHomeViewModel> BuildHomeAsync(ApplicationUser user)
    {
        var enrollments = await _enrollments.FindAsync(e => e.StudentId == user.Id);
        var classIds = enrollments.Select(e => e.CourseClassId).ToHashSet();
        var allClasses = await _classes.GetAllAsync();
        var myClasses = allClasses.Where(c => classIds.Contains(c.Id)).ToList();

        var announcements = new List<string>();
        foreach (var course in myClasses)
        {
            var posts = await _announcements.FindAsync(a => a.CourseClassId == course.Id);
            announcements.AddRange(posts
                .OrderByDescending(a => a.CreatedAt)
                .Take(3)
                .Select(a => $"{course.Title}: {a.Title}"));
        }

        var wiki = await _wiki.FindAsync(w => w.AuthorId == user.Id);

        return new StudentHomeViewModel
        {
            Name = HttpContext.Session.GetString("FullName")
                ?? user.FullName
                ?? User.Identity?.Name
                ?? "Student",
            Classes = myClasses.Select(c => new ClassListItem
            {
                Id = c.Id,
                Title = c.Title,
                InviteCode = c.InviteCode
            }).ToList(),
            Marks = ["Marksheet visibility comes in a later milestone."],
            Wiki = wiki.OrderByDescending(w => w.CreatedAt).Select(w => new WikiListItem
            {
                Id = w.Id,
                Title = w.Title,
                Status = w.Status.ToString()
            }).ToList(),
            Announcements = announcements.Take(5).ToList(),
            InviteCode = HttpContext.Session.GetString("LastInviteCode") ?? ""
        };
    }
}
