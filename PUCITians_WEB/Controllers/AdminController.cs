using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Roles = "Admin")]
[Authorize(Policy = "AdminPortal")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRepository<CourseClass> _classes;
    private readonly IRepository<WikiPost> _wiki;
    private readonly NotificationService _notifications;
    private readonly IMemoryCache _cache;
    private readonly DapperQueryService _dapper;
    private readonly IInviteCodeService _inviteCodes;
    private readonly ApplicationDbContext _db;
    private readonly ActivityWriter _activity;

    public AdminController(
        UserManager<ApplicationUser> userManager,
        IRepository<CourseClass> classes,
        IRepository<WikiPost> wiki,
        NotificationService notifications,
        IMemoryCache cache,
        DapperQueryService dapper,
        IInviteCodeService inviteCodes,
        ApplicationDbContext db,
        ActivityWriter activity)
    {
        _userManager = userManager;
        _classes = classes;
        _wiki = wiki;
        _notifications = notifications;
        _cache = cache;
        _dapper = dapper;
        _inviteCodes = inviteCodes;
        _db = db;
        _activity = activity;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var model = await BuildHomeAsync(user);
        const int size = 12;
        model.TotalClasses = model.Classes.Count;
        model.PageCount = Math.Max(1, (int)Math.Ceiling(model.TotalClasses / (double)size));
        model.Page = Math.Clamp(page, 1, model.PageCount);
        model.Classes = model.Classes.Skip((model.Page - 1) * size).Take(size).ToList();
        model.Notices = await LoadNoticesAsync();
        return View(model);
    }

    public async Task<IActionResult> Review(int page = 1)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var model = await BuildHomeAsync(user);
        const int size = 8;
        model.TotalClasses = model.PendingPosts.Count;
        model.PageCount = Math.Max(1, (int)Math.Ceiling(model.TotalClasses / (double)size));
        model.Page = Math.Clamp(page, 1, model.PageCount);
        model.PendingPosts = model.PendingPosts.Skip((model.Page - 1) * size).Take(size).ToList();
        return View(model);
    }

    public async Task<IActionResult> Users(int page = 1)
    {
        var users = await LoadUsersAsync();
        const int size = 20;
        var pageCount = Math.Max(1, (int)Math.Ceiling(users.Count / (double)size));
        page = Math.Clamp(page, 1, pageCount);
        var model = new AdminHomeViewModel
        {
            Name = HttpContext.Session.GetString("FullName") ?? "Admin",
            Users = users.Skip((page - 1) * size).Take(size).ToList(),
            Page = page,
            PageCount = pageCount,
            TotalClasses = users.Count
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Announce(string title, string body)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(body))
        {
            TempData["Error"] = "Announcement title and body are required.";
            return RedirectToAction(nameof(Index));
        }

        _db.CampusNotices.Add(new CampusNotice
        {
            Title = title.Trim(),
            Body = body.Trim(),
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        var ids = _userManager.Users.Select(u => u.Id).ToList();
        await _notifications.NotifyManyAsync(ids, $"Campus: {title.Trim()}", "/");
        await _activity.WriteAsync(user.Id, "Announce", title.Trim());
        TempData["Success"] = "Campus announcement sent.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<CampusNoticeItem>> LoadNoticesAsync()
    {
        return await _db.CampusNotices
            .OrderByDescending(n => n.CreatedAt)
            .Take(3)
            .Select(n => new CampusNoticeItem { Title = n.Title, Body = n.Body, CreatedAt = n.CreatedAt })
            .ToListAsync();
    }

    public async Task<IActionResult> Activity()
    {
        var logs = await _db.ActivityLogs.OrderByDescending(a => a.CreatedAt).Take(80).ToListAsync();
        var items = new List<ActivityItem>();
        foreach (var log in logs)
        {
            var person = string.IsNullOrWhiteSpace(log.UserId) ? null : await _userManager.FindByIdAsync(log.UserId);
            items.Add(new ActivityItem
            {
                Who = person?.FullName ?? person?.Email ?? "Campus",
                Action = log.Action,
                Detail = log.Detail,
                CreatedAt = log.CreatedAt
            });
        }

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ArchiveClass(int id)
    {
        var course = await _db.CourseClasses.FindAsync(id);
        if (course == null)
        {
            TempData["Error"] = "Class not found.";
            return RedirectToAction(nameof(Index));
        }

        course.IsArchived = !course.IsArchived;
        await _db.SaveChangesAsync();
        _cache.Remove(CacheKeys.ClassesAll);
        _cache.Remove(CacheKeys.CampusStats);
        _cache.Remove(CacheKeys.ClassSizes);

        var admin = await _userManager.GetUserAsync(User);
        if (admin != null)
            await _activity.WriteAsync(admin.Id, course.IsArchived ? "Archive" : "Restore", course.Title);

        TempData["Success"] = course.IsArchived ? $"{course.Title} is archived." : $"{course.Title} is back on the class list.";
        return RedirectToAction(nameof(Index));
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

        var invite = _inviteCodes.Create(newClassTitle);
        await _classes.AddAsync(new CourseClass
        {
            Title = newClassTitle.Trim(),
            InviteCode = invite,
            TeacherId = teacher.Id,
            CreatedAt = DateTime.UtcNow
        });
        await _classes.SaveChangesAsync();

        _cache.Remove(CacheKeys.ClassesAll);
        _cache.Remove(CacheKeys.CampusStats);
        _cache.Remove(CacheKeys.ClassSizes);
        TempData["Success"] = $"Created class with invite code {invite}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string userId, string role)
    {
        if (role is not ("Student" or "Teacher" or "Admin"))
        {
            TempData["Error"] = "Pick a valid role.";
            return RedirectToAction(nameof(Users));
        }

        var target = await _userManager.FindByIdAsync(userId);
        if (target == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        var current = await _userManager.GetRolesAsync(target);
        if (current.Count > 0)
            await _userManager.RemoveFromRolesAsync(target, current);
        await _userManager.AddToRoleAsync(target, role);

        TempData["Success"] = $"{target.Email} is now {role}.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveWiki(int id, string? back)
    {
        return await ReviewWiki(id, WikiStatus.Approved, back);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectWiki(int id, string? back)
    {
        return await ReviewWiki(id, WikiStatus.Rejected, back);
    }

    private async Task<IActionResult> ReviewWiki(int id, WikiStatus status, string? back)
    {
        var post = await _wiki.GetByIdAsync(id);
        if (post == null)
        {
            TempData["Error"] = "Wiki post not found.";
            return RedirectToAction(nameof(Review));
        }

        post.Status = status;
        post.ReviewedAt = DateTime.UtcNow;
        _wiki.Update(post);
        await _wiki.SaveChangesAsync();

        _cache.Remove(CacheKeys.WikiPending);
        _cache.Remove(CacheKeys.WikiApproved);
        _cache.Remove(CacheKeys.CampusStats);

        var verb = status == WikiStatus.Approved ? "approved" : "rejected";
        await _notifications.NotifyAsync(
            post.AuthorId,
            $"Your wiki post \"{post.Title}\" was {verb}.",
            "/Wiki");

        TempData["Success"] = $"Wiki post {verb}.";
        if (!string.IsNullOrWhiteSpace(back) && Url.IsLocalUrl(back))
            return Redirect(back);
        return RedirectToAction(nameof(Review));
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

        var fromCache = _cache.TryGetValue(CacheKeys.CampusStats, out CampusCounts? counts) && counts != null;
        if (!fromCache)
        {
            counts = await _dapper.GetCountsAsync();
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30));
            _cache.Set(CacheKeys.CampusStats, counts, cacheEntryOptions);
        }

        if (!_cache.TryGetValue(CacheKeys.ClassSizes, out IReadOnlyList<ClassEnrollmentRow>? sizes) || sizes == null)
        {
            sizes = await _dapper.GetClassSizesAsync();
            _cache.Set(CacheKeys.ClassSizes, sizes, new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30)));
        }

        return new AdminHomeViewModel
        {
            Name = HttpContext.Session.GetString("FullName")
                ?? user.FullName
                ?? User.Identity?.Name
                ?? "Admin",
            Classes = await ToClassItems(classes),
            PendingPosts = pending.Select(w => new WikiListItem
            {
                Id = w.Id,
                Title = w.Title,
                Status = w.Status.ToString(),
                Body = w.Body
            }).ToList(),
            TeacherEmail = "teacher@pucit.edu.pk",
            Counts = counts ?? new CampusCounts(),
            ClassSizes = sizes.ToList(),
            StatsFromCache = fromCache
        };
    }

    private async Task<List<ClassListItem>> ToClassItems(IEnumerable<CourseClass> classes)
    {
        var items = new List<ClassListItem>();
        foreach (var course in classes.OrderBy(c => c.Title))
        {
            var teacher = await _userManager.FindByIdAsync(course.TeacherId);
            items.Add(new ClassListItem
            {
                Id = course.Id,
                Title = course.Title,
                InviteCode = course.InviteCode,
                TeacherName = teacher?.FullName ?? "",
                IsArchived = course.IsArchived,
                Cohort = string.IsNullOrWhiteSpace(course.Program) ? "" : $"B{course.Program} F{course.Batch} {(course.Section == "A" ? "Afternoon" : course.Section == "B" ? "Morning and Afternoon" : "Morning")}"
            });
        }

        return items;
    }

    private async Task<List<UserListItem>> LoadUsersAsync()
    {
        var list = new List<UserListItem>();
        foreach (var user in _userManager.Users.OrderBy(u => u.Email).ToList())
        {
            var roles = await _userManager.GetRolesAsync(user);
            list.Add(new UserListItem
            {
                Id = user.Id,
                Email = user.Email ?? "",
                FullName = user.FullName ?? "",
                Role = roles.FirstOrDefault() ?? ""
            });
        }

        return list;
    }
}
