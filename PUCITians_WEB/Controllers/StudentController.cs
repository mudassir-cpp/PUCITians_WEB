using System.Text.Json;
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

[Authorize(Roles = "Student")]
[Authorize(Policy = "PucitCampus")]
public class StudentController : Controller
{
    private const string PrefsCookie = "pucit_prefs";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRepository<CourseClass> _classes;
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IRepository<Announcement> _announcements;
    private readonly IRepository<WikiPost> _wiki;
    private readonly IRepository<Material> _materials;
    private readonly IRepository<MarkColumn> _columns;
    private readonly IRepository<MarkEntry> _entries;
    private readonly IMemoryCache _cache;
    private readonly DapperQueryService _dapper;
    private readonly AutoEnrollService _autoEnroll;
    private readonly ClassBoardService _board;

    public StudentController(
        UserManager<ApplicationUser> userManager,
        IRepository<CourseClass> classes,
        IRepository<Enrollment> enrollments,
        IRepository<Announcement> announcements,
        IRepository<WikiPost> wiki,
        IRepository<Material> materials,
        IRepository<MarkColumn> columns,
        IRepository<MarkEntry> entries,
        IMemoryCache cache,
        DapperQueryService dapper,
        AutoEnrollService autoEnroll,
        ClassBoardService board)
    {
        _userManager = userManager;
        _classes = classes;
        _enrollments = enrollments;
        _announcements = announcements;
        _wiki = wiki;
        _materials = materials;
        _columns = columns;
        _entries = entries;
        _cache = cache;
        _dapper = dapper;
        _autoEnroll = autoEnroll;
        _board = board;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _autoEnroll.EnrollAsync(user);
        var model = await BuildHomeAsync(user);
        const int size = 12;
        model.TotalClasses = model.Classes.Count;
        model.PageCount = Math.Max(1, (int)Math.Ceiling(model.TotalClasses / (double)size));
        model.Page = Math.Clamp(page, 1, model.PageCount);
        model.Classes = model.Classes.Skip((model.Page - 1) * size).Take(size).ToList();
        var db = HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
        model.Notices = await db.CampusNotices.OrderByDescending(n => n.CreatedAt).Take(3)
            .Select(n => new CampusNoticeItem { Title = n.Title, Body = n.Body, CreatedAt = n.CreatedAt })
            .ToListAsync();
        return View(model);
    }

    public async Task<IActionResult> Todo()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        return View(await BuildTodoAsync(user));
    }

    [HttpGet]
    public async Task<IActionResult> JoinLink(string? code)
    {
        return await JoinCore(code, redirectToClass: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(string inviteCode)
    {
        return await JoinCore(inviteCode, redirectToClass: false);
    }

    public async Task<IActionResult> Class(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var page = await BuildClassAsync(user, id, teacherView: false);
        if (page == null)
        {
            TempData["Error"] = "Join that class before opening it.";
            return RedirectToAction(nameof(Index));
        }

        await _board.FillAsync(page, user, teacherView: false);
        ViewBag.ClassId = page.Id;
        ViewBag.CanTeach = false;
        SavePrefs(id, page.InviteCode);
        return View(page);
    }

    public async Task<IActionResult> Feed(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var page = await BuildClassAsync(user, id, teacherView: false);
        if (page == null)
            return NotFound();

        await _board.FillAsync(page, user, teacherView: false);
        ViewBag.ClassId = page.Id;
        ViewBag.CanTeach = false;
        return PartialView("_AnnouncementFeed", page.Announcements);
    }

    public async Task<IActionResult> PrintMarks(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var page = await BuildClassAsync(user, id, teacherView: false);
        if (page == null)
            return RedirectToAction(nameof(Index));

        return View(page);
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
            return RedirectToAction("Index", "Wiki", new { tab = "drafts" });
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
        _cache.Remove(CacheKeys.WikiApproved);
        _cache.Remove(CacheKeys.CampusStats);

        TempData["Success"] = "Wiki draft submitted for approval.";
        return RedirectToAction("Index", "Wiki", new { tab = "drafts" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        await _dapper.MarkNotificationsReadAsync(user.Id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> JoinCore(string? inviteCode, bool redirectToClass)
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
        if (existing.Count == 0)
        {
            await _enrollments.AddAsync(new Enrollment
            {
                CourseClassId = course.Id,
                StudentId = user.Id,
                JoinedAt = DateTime.UtcNow
            });
            await _enrollments.SaveChangesAsync();
            _cache.Remove(CacheKeys.CampusStats);
            _cache.Remove(CacheKeys.ClassSizes);
            TempData["Success"] = $"Joined {course.Title}.";
        }
        else if (!redirectToClass)
        {
            TempData["Error"] = "You are already in that class.";
            return RedirectToAction(nameof(Index));
        }

        SavePrefs(course.Id, course.InviteCode);
        if (redirectToClass)
            return RedirectToAction(nameof(Class), new { id = course.Id });

        return RedirectToAction(nameof(Index));
    }

    private async Task<StudentHomeViewModel> BuildHomeAsync(ApplicationUser user)
    {
        var enrollments = await _enrollments.FindAsync(e => e.StudentId == user.Id);
        var classIds = enrollments.Select(e => e.CourseClassId).ToHashSet();
        var allClasses = await _classes.GetAllAsync();
        var myClasses = allClasses.Where(c => classIds.Contains(c.Id) && !c.IsArchived).ToList();

        var announcements = new List<string>();
        var marks = new List<string>();
        foreach (var course in myClasses)
        {
            var posts = await _announcements.FindAsync(a => a.CourseClassId == course.Id);
            announcements.AddRange(posts
                .OrderByDescending(a => a.CreatedAt)
                .Take(3)
                .Select(a => $"{course.Title}: {a.Title}"));

            var columns = await _columns.FindAsync(c => c.CourseClassId == course.Id && c.VisibleToStudents);
            foreach (var column in columns)
            {
                var entry = (await _entries.FindAsync(e => e.MarkColumnId == column.Id && e.StudentId == user.Id)).FirstOrDefault();
                marks.Add($"{course.Title}: {column.Name} = {(entry == null ? "—" : entry.Score.ToString("0.##"))}");
            }
        }

        var wiki = await _wiki.FindAsync(w => w.AuthorId == user.Id);
        var approved = await _wiki.FindAsync(w => w.Status == WikiStatus.Approved);
        var prefs = ReadPrefs();

        return new StudentHomeViewModel
        {
            Name = HttpContext.Session.GetString("FullName")
                ?? user.FullName
                ?? User.Identity?.Name
                ?? "Student",
            Classes = await ToClassItems(myClasses),
            Marks = marks.Count == 0 ? ["No visible marks yet."] : marks,
            Wiki = wiki.OrderByDescending(w => w.CreatedAt).Select(w => new WikiListItem
            {
                Id = w.Id,
                Title = w.Title,
                Status = w.Status.ToString()
            }).ToList(),
            ApprovedWiki = approved.OrderByDescending(w => w.CreatedAt).Take(5).Select(w => new WikiListItem
            {
                Id = w.Id,
                Title = w.Title,
                Status = "Approved",
                Body = w.Body
            }).ToList(),
            Announcements = announcements.Take(5).ToList(),
            InviteCode = HttpContext.Session.GetString("LastInviteCode") ?? prefs.LastInviteCode,
            LastClassId = prefs.LastClassId
        };
    }

    private static string CohortLabel(CourseClass course)
    {
        if (string.IsNullOrWhiteSpace(course.Program) || course.Batch == 0)
            return "";

        var section = course.Section switch
        {
            "A" => "Afternoon",
            "B" => "Morning and Afternoon",
            _ => "Morning"
        };
        return $"B{course.Program} F{course.Batch} {section}";
    }

    private async Task<List<ClassListItem>> ToClassItems(IEnumerable<CourseClass> courses)
    {
        var items = new List<ClassListItem>();
        foreach (var course in courses)
        {
            var teacher = await _userManager.FindByIdAsync(course.TeacherId);
            items.Add(new ClassListItem
            {
                Id = course.Id,
                Title = course.Title,
                InviteCode = course.InviteCode,
                TeacherName = teacher?.FullName ?? "",
                Cohort = CohortLabel(course)
            });
        }

        return items;
    }

    private async Task<List<TodoItem>> BuildTodoAsync(ApplicationUser user)
    {
        var enrollments = await _enrollments.FindAsync(e => e.StudentId == user.Id);
        var items = new List<TodoItem>();

        foreach (var enrollment in enrollments)
        {
            var course = await _classes.GetByIdAsync(enrollment.CourseClassId);
            if (course == null)
                continue;

            var posts = await _announcements.FindAsync(a => a.CourseClassId == course.Id);
            items.AddRange(posts.Select(a => new TodoItem
            {
                ClassId = course.Id,
                ClassTitle = course.Title,
                Title = a.Title,
                Body = a.Body,
                CreatedAt = a.CreatedAt
            }));
        }

        var db = HttpContext.RequestServices.GetRequiredService<PUCITians_WEB.Data.ApplicationDbContext>();
        var ids = enrollments.Select(e => e.CourseClassId).ToList();
        var assignments = db.Assignments.Where(a => ids.Contains(a.CourseClassId)).ToList();
        foreach (var assignment in assignments)
        {
            var course = await _classes.GetByIdAsync(assignment.CourseClassId);
            items.Add(new TodoItem
            {
                ClassId = assignment.CourseClassId,
                ClassTitle = course?.Title ?? "",
                Title = assignment.Title,
                Body = assignment.Details,
                CreatedAt = assignment.CreatedAt,
                DueAt = assignment.DueAt,
                Overdue = DateTime.UtcNow > assignment.DueAt,
                Kind = "Assignment"
            });
        }
        var quizzes = db.Quizzes.Where(q => ids.Contains(q.CourseClassId)).ToList();
        foreach (var quiz in quizzes)
        {
            var course = await _classes.GetByIdAsync(quiz.CourseClassId);
            items.Add(new TodoItem
            {
                ClassId = quiz.CourseClassId,
                ClassTitle = course?.Title ?? "",
                Title = quiz.Title,
                Body = "Quiz",
                CreatedAt = quiz.DueAt,
                DueAt = quiz.DueAt,
                Overdue = DateTime.UtcNow > quiz.DueAt,
                Kind = "Quiz"
            });
        }

        return items.OrderByDescending(i => i.CreatedAt).ToList();
    }

    private async Task<ClassPageViewModel?> BuildClassAsync(ApplicationUser user, int id, bool teacherView)
    {
        var course = await _classes.GetByIdAsync(id);
        if (course == null || course.IsArchived)
            return null;

        if (!teacherView)
        {
            var enrolled = await _enrollments.FindAsync(e => e.CourseClassId == id && e.StudentId == user.Id);
            if (enrolled.Count == 0)
                return null;
        }

        var announcements = await _announcements.FindAsync(a => a.CourseClassId == id);
        var materials = await _materials.FindAsync(m => m.CourseClassId == id);
        var columns = await _columns.FindAsync(c => c.CourseClassId == id);
        var visible = new List<VisibleMarkItem>();

        foreach (var column in columns.Where(c => c.VisibleToStudents))
        {
            var entry = (await _entries.FindAsync(e => e.MarkColumnId == column.Id && e.StudentId == user.Id)).FirstOrDefault();
            visible.Add(new VisibleMarkItem
            {
                Column = column.Name,
                Score = entry?.Score
            });
        }

        var instructor = await _userManager.FindByIdAsync(course.TeacherId);

        return new ClassPageViewModel
        {
            Id = course.Id,
            Title = course.Title,
            InviteCode = course.InviteCode,
            Instructor = instructor?.FullName ?? "",
            Role = "Student",
            Announcements = announcements.OrderByDescending(a => a.CreatedAt).Select(a => new AnnouncementItem
            {
                Title = a.Title,
                Body = a.Body,
                CreatedAt = a.CreatedAt
            }).ToList(),
            Materials = materials
                .OrderBy(m => string.IsNullOrEmpty(m.Code) ? 1 : 0)
                .ThenBy(m => m.Code)
                .ThenByDescending(m => m.CreatedAt)
                .Select(m => new MaterialItem
                {
                    Id = m.Id,
                    Code = m.Code,
                    Title = m.Title,
                    Url = m.Url,
                    Kind = m.Kind
                }).ToList(),
            VisibleMarks = visible
        };
    }

    private CampusPrefs ReadPrefs()
    {
        if (!Request.Cookies.TryGetValue(PrefsCookie, out var json) || string.IsNullOrWhiteSpace(json))
            return new CampusPrefs();

        try
        {
            return JsonSerializer.Deserialize<CampusPrefs>(json) ?? new CampusPrefs();
        }
        catch (JsonException)
        {
            return new CampusPrefs();
        }
    }

    private void SavePrefs(int classId, string inviteCode)
    {
        var prefs = new CampusPrefs { LastClassId = classId, LastInviteCode = inviteCode };
        Response.Cookies.Append(PrefsCookie, JsonSerializer.Serialize(prefs), new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(14),
            HttpOnly = true,
            IsEssential = true
        });
    }
}
