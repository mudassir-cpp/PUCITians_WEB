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

[Authorize]
[Authorize(Policy = "PucitCampus")]
public class TeacherController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IRepository<CourseClass> _classes;
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IRepository<Announcement> _announcements;
    private readonly IRepository<Material> _materials;
    private readonly IRepository<MarkColumn> _columns;
    private readonly IRepository<MarkEntry> _entries;
    private readonly NotificationService _notifications;
    private readonly IMemoryCache _cache;
    private readonly ClassBoardService _board;
    private readonly ClassAccess _access;
    private readonly ApplicationDbContext _db;

    public TeacherController(
        UserManager<ApplicationUser> userManager,
        IRepository<CourseClass> classes,
        IRepository<Enrollment> enrollments,
        IRepository<Announcement> announcements,
        IRepository<Material> materials,
        IRepository<MarkColumn> columns,
        IRepository<MarkEntry> entries,
        NotificationService notifications,
        IMemoryCache cache,
        ClassBoardService board,
        ClassAccess access,
        ApplicationDbContext db)
    {
        _userManager = userManager;
        _classes = classes;
        _enrollments = enrollments;
        _announcements = announcements;
        _materials = materials;
        _columns = columns;
        _entries = entries;
        _notifications = notifications;
        _cache = cache;
        _board = board;
        _access = access;
        _db = db;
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
        model.Notices = await _db.CampusNotices.OrderByDescending(n => n.CreatedAt).Take(3)
            .Select(n => new CampusNoticeItem { Title = n.Title, Body = n.Body, CreatedAt = n.CreatedAt })
            .ToListAsync();
        return View(model);
    }

    public async Task<IActionResult> Class(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var page = await BuildClassAsync(user, id);
        if (page == null)
        {
            TempData["Error"] = "Pick one of your classes.";
            return RedirectToAction(nameof(Index));
        }

        await _board.FillAsync(page, user, teacherView: true);
        ViewBag.ClassId = page.Id;
        ViewBag.CanTeach = true;
        return View(page);
    }

    public async Task<IActionResult> Feed(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var page = await BuildClassAsync(user, id);
        if (page == null)
            return NotFound();

        await _board.FillAsync(page, user, teacherView: true);
        ViewBag.ClassId = page.Id;
        ViewBag.CanTeach = true;
        return PartialView("_AnnouncementFeed", page.Announcements);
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
            return RedirectToAction(nameof(Class), new { id = selectedClassId });
        }

        var course = await OwnedClass(user, selectedClassId);
        if (course == null)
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
            $"/Student/Class/{course.Id}");

        _cache.Remove(CacheKeys.ClassesAll);
        TempData["Success"] = "Announcement posted.";
        return RedirectToAction(nameof(Class), new { id = course.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMaterial(int id, string materialTitle, string materialUrl, string materialKind)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var course = await OwnedClass(user, id);
        if (course == null)
            return RedirectToAction(nameof(Index));

        if (string.IsNullOrWhiteSpace(materialTitle) || string.IsNullOrWhiteSpace(materialUrl))
        {
            TempData["Error"] = "Material title and link are required.";
            return RedirectToAction(nameof(Class), new { id, tab = "work" });
        }

        await _materials.AddAsync(new Material
        {
            CourseClassId = course.Id,
            Title = materialTitle.Trim(),
            Url = materialUrl.Trim(),
            Kind = string.IsNullOrWhiteSpace(materialKind) ? "Slides" : materialKind.Trim(),
            CreatedAt = DateTime.UtcNow
        });
        await _materials.SaveChangesAsync();

        TempData["Success"] = "Material added.";
        return RedirectToAction(nameof(Class), new { id, tab = "work" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageMarks")]
    public async Task<IActionResult> AddColumn(int id, string columnName)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var course = await OwnedClass(user, id);
        if (course == null)
            return RedirectToAction(nameof(Index));

        if (string.IsNullOrWhiteSpace(columnName))
        {
            TempData["Error"] = "Column name is required.";
            return RedirectToAction(nameof(Class), new { id, tab = "grades" });
        }

        await _columns.AddAsync(new MarkColumn
        {
            CourseClassId = course.Id,
            Name = columnName.Trim(),
            VisibleToStudents = false
        });
        await _columns.SaveChangesAsync();

        TempData["Success"] = "Mark column added. It stays hidden until you show it.";
        return RedirectToAction(nameof(Class), new { id, tab = "grades" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageMarks")]
    public async Task<IActionResult> ToggleColumn(int id, int columnId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var course = await OwnedClass(user, id);
        var column = await _columns.GetByIdAsync(columnId);
        if (course == null || column == null || column.CourseClassId != course.Id)
        {
            TempData["Error"] = "Column not found.";
            return RedirectToAction(nameof(Index));
        }

        column.VisibleToStudents = !column.VisibleToStudents;
        _columns.Update(column);
        await _columns.SaveChangesAsync();

        TempData["Success"] = column.VisibleToStudents ? "Students can see this column." : "Column hidden from students.";
        return RedirectToAction(nameof(Class), new { id, tab = "grades" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanManageMarks")]
    public async Task<IActionResult> SaveMarks(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var course = await OwnedClass(user, id);
        if (course == null)
            return RedirectToAction(nameof(Index));

        var columns = await _columns.FindAsync(c => c.CourseClassId == id);
        var enrollments = await _enrollments.FindAsync(e => e.CourseClassId == id);

        foreach (var column in columns)
        {
            foreach (var enrollment in enrollments)
            {
                var key = $"score_{column.Id}_{enrollment.StudentId}";
                if (!decimal.TryParse(Request.Form[key], out var score))
                    continue;

                var existing = (await _entries.FindAsync(e => e.MarkColumnId == column.Id && e.StudentId == enrollment.StudentId)).FirstOrDefault();
                if (existing == null)
                {
                    await _entries.AddAsync(new MarkEntry
                    {
                        MarkColumnId = column.Id,
                        StudentId = enrollment.StudentId,
                        Score = score
                    });
                }
                else
                {
                    var tracked = await _entries.GetByIdAsync(existing.Id);
                    if (tracked == null)
                        continue;
                    tracked.Score = score;
                    _entries.Update(tracked);
                }
            }
        }

        await _entries.SaveChangesAsync();
        TempData["Success"] = "Marks saved.";
        return RedirectToAction(nameof(Class), new { id, tab = "grades" });
    }

    private async Task<TeacherHomeViewModel> BuildHomeAsync(ApplicationUser user)
    {
        var helped = await _db.ClassAssistants.Where(a => a.UserId == user.Id).Select(a => a.CourseClassId).ToListAsync();
        var myClasses = (await _classes.GetAllAsync()).Where(c => !c.IsArchived && (c.TeacherId == user.Id || helped.Contains(c.Id))).ToList();
        var marksheet = new List<string>();
        foreach (var course in myClasses)
        {
            var columns = await _columns.FindAsync(c => c.CourseClassId == course.Id);
            if (columns.Count == 0)
            {
                marksheet.Add($"{course.Title}: no mark columns yet");
                continue;
            }

            foreach (var column in columns)
            {
                var visibility = column.VisibleToStudents ? "Visible to students" : "Hidden";
                marksheet.Add($"{course.Title}: {column.Name} - {visibility}");
            }
        }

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
                InviteCode = c.InviteCode,
                TeacherName = user.FullName ?? "",
                Cohort = string.IsNullOrWhiteSpace(c.Program) ? "" : $"B{c.Program} F{c.Batch} {(c.Section == "A" ? "Afternoon" : c.Section == "B" ? "Morning and Afternoon" : "Morning")}"
            }).ToList(),
            Marksheet = marksheet,
            SelectedClassId = myClasses.FirstOrDefault()?.Id ?? 0
        };
    }

    private async Task<ClassPageViewModel?> BuildClassAsync(ApplicationUser user, int id)
    {
        var course = await OwnedClass(user, id);
        if (course == null)
            return null;

        var announcements = await _announcements.FindAsync(a => a.CourseClassId == id);
        var materials = await _materials.FindAsync(m => m.CourseClassId == id);
        var columns = (await _columns.FindAsync(c => c.CourseClassId == id)).OrderBy(c => c.Id).ToList();
        var enrollments = await _enrollments.FindAsync(e => e.CourseClassId == id);
        var rows = new List<StudentMarkRow>();

        foreach (var enrollment in enrollments)
        {
            var student = await _userManager.FindByIdAsync(enrollment.StudentId);
            var row = new StudentMarkRow
            {
                StudentId = enrollment.StudentId,
                Name = student?.FullName ?? student?.Email ?? "Student",
                RollNumber = student?.RollNumber ?? ""
            };

            foreach (var column in columns)
            {
                var entry = (await _entries.FindAsync(e => e.MarkColumnId == column.Id && e.StudentId == enrollment.StudentId)).FirstOrDefault();
                row.Scores[column.Id] = entry?.Score;
            }

            rows.Add(row);
        }

        return new ClassPageViewModel
        {
            Id = course.Id,
            Title = course.Title,
            InviteCode = course.InviteCode,
            Instructor = user.FullName ?? "",
            Role = "Teacher",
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
            Columns = columns.Select(c => new MarkColumnItem
            {
                Id = c.Id,
                Name = c.Name,
                VisibleToStudents = c.VisibleToStudents
            }).ToList(),
            Rows = rows
        };
    }

    private async Task<CourseClass?> OwnedClass(ApplicationUser user, int id)
    {
        var course = await _classes.GetByIdAsync(id);
        if (course == null || course.IsArchived || !await _access.CanTeachAsync(user.Id, course.Id))
            return null;
        return course;
    }
}
