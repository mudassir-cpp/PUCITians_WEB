using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Policy = "PucitCampus")]
public class CampusController : Controller
{
    private static readonly HashSet<string> AllowedExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".zip", ".png", ".jpg", ".jpeg", ".txt", ".cpp", ".h", ".py", ".cs"
    };

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ClassAccess _access;
    private readonly ActivityWriter _activity;
    private readonly IHostEnvironment _env;

    public CampusController(ApplicationDbContext db, UserManager<ApplicationUser> users, ClassAccess access, ActivityWriter activity, IHostEnvironment env)
    {
        _db = db;
        _users = users;
        _access = access;
        _activity = activity;
        _env = env;
    }

    [HttpGet("/Search")]
    public async Task<IActionResult> Search(string? q)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        q = (q ?? "").Trim();
        var hits = new List<SearchHit>();
        if (q.Length >= 2)
        {
            var classIds = await VisibleClassIds(user);
            var classes = await _db.CourseClasses.Where(c => classIds.Contains(c.Id) && c.Title.Contains(q)).Take(12).ToListAsync();
            hits.AddRange(classes.Select(c => new SearchHit
            {
                Kind = "Class",
                Title = c.Title,
                Detail = c.InviteCode,
                    Url = ClassUrl(c.Id)
                }));

            var posts = await _db.Announcements.Where(a => classIds.Contains(a.CourseClassId) && (a.Title.Contains(q) || a.Body.Contains(q))).Take(12).ToListAsync();
            foreach (var post in posts)
            {
                var course = await _db.CourseClasses.FindAsync(post.CourseClassId);
                hits.Add(new SearchHit
                {
                    Kind = "Announcement",
                    Title = post.Title,
                    Detail = course?.Title ?? "",
                    Url = ClassUrl(post.CourseClassId) + "?tab=stream"
                });
            }

            var folders = await _db.Materials.Where(m => classIds.Contains(m.CourseClassId) && m.Title.Contains(q)).Take(12).ToListAsync();
            hits.AddRange(folders.Select(m => new SearchHit
            {
                Kind = "Material",
                Title = m.Title,
                Detail = m.Kind,
                Url = m.Url
            }));
        }

        ViewBag.Query = q;
        return View(hits);
    }

    [HttpGet("/Today")]
    public async Task<IActionResult> Today()
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        var day = CampusToday().DayOfWeek;
        var meetDay = day == DayOfWeek.Sunday ? 0 : (int)day;
        var classIds = await VisibleClassIds(user);
        var classes = await _db.CourseClasses.Where(c => classIds.Contains(c.Id) && !c.IsArchived && c.MeetDay == meetDay).OrderBy(c => c.MeetTime).ToListAsync();
        var items = new List<DayClassItem>();
        foreach (var course in classes)
        {
            var teacher = await _users.FindByIdAsync(course.TeacherId);
            items.Add(new DayClassItem { Id = course.Id, Title = course.Title, MeetTime = course.MeetTime, Teacher = teacher?.FullName ?? "" });
        }
        ViewBag.DayName = CampusToday().ToString("dddd, dd MMM");
        return View(items);
    }

    [HttpGet("/Calendar")]
    public async Task<IActionResult> Calendar(int? year, int? month)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        var today = CampusToday();
        var y = year ?? today.Year;
        var m = month ?? today.Month;
        var start = new DateTime(y, m, 1);
        var end = start.AddMonths(1);
        var classIds = await VisibleClassIds(user);
        var classes = await _db.CourseClasses.Where(c => classIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.Title);
        var items = new List<CalendarItem>();
        var assignments = await _db.Assignments.Where(a => classIds.Contains(a.CourseClassId) && a.DueAt >= start && a.DueAt < end).ToListAsync();
        items.AddRange(assignments.Select(a => new CalendarItem { Day = a.DueAt, Title = a.Title, ClassTitle = classes.GetValueOrDefault(a.CourseClassId) ?? "", Kind = "Assignment" }));
        var quizzes = await _db.Quizzes.Where(a => classIds.Contains(a.CourseClassId) && a.DueAt >= start && a.DueAt < end).ToListAsync();
        items.AddRange(quizzes.Select(a => new CalendarItem { Day = a.DueAt, Title = a.Title, ClassTitle = classes.GetValueOrDefault(a.CourseClassId) ?? "", Kind = "Quiz" }));
        ViewBag.Year = y;
        ViewBag.Month = m;
        ViewBag.Label = start.ToString("MMMM yyyy");
        return View(items.OrderBy(i => i.Day).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Comment(int classId, int announcementId, string body, string? back)
    {
        var user = await RequireOpen(classId);
        if (user == null) return RedirectToAction("Index", "Student");
        var post = await _db.Announcements.FirstOrDefaultAsync(a => a.Id == announcementId && a.CourseClassId == classId);
        if (post != null && !string.IsNullOrWhiteSpace(body))
        {
            _db.AnnouncementComments.Add(new AnnouncementComment
            {
                AnnouncementId = announcementId,
                AuthorId = user.Id,
                Body = body.Trim(),
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }
        return Redirect(back ?? $"/Student/Class/{classId}?tab=stream");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Chat(int classId, string body, string? back)
    {
        var user = await RequireOpen(classId);
        if (user == null) return RedirectToAction("Index", "Student");
        if (!string.IsNullOrWhiteSpace(body))
        {
            _db.ChatMessages.Add(new ChatMessage { CourseClassId = classId, AuthorId = user.Id, Body = body.Trim(), CreatedAt = DateTime.UtcNow });
            await _db.SaveChangesAsync();
        }
        return Redirect(back ?? $"/Student/Class/{classId}?tab=chat");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitAssignment(int classId, int assignmentId, IFormFile? file)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        var enrolled = await _db.Enrollments.AnyAsync(e => e.CourseClassId == classId && e.StudentId == user.Id);
        var assignment = await _db.Assignments.FirstOrDefaultAsync(a => a.Id == assignmentId && a.CourseClassId == classId);
        if (!enrolled || assignment == null || file == null)
        {
            TempData["Error"] = "Choose a file for an assignment in a class you joined.";
            return Redirect($"/Student/Class/{classId}?tab=work");
        }

        var late = DateTime.UtcNow > assignment.DueAt;
        if (late && !assignment.AllowLate)
        {
            TempData["Error"] = "This assignment is closed. The due date has passed.";
            return Redirect($"/Student/Class/{classId}?tab=work");
        }

        var saved = await SaveUpload(file, "submissions");
        if (saved == null)
        {
            TempData["Error"] = "Use a PDF, Office, zip, image, or code file under 8 MB.";
            return Redirect($"/Student/Class/{classId}?tab=work");
        }

        var existing = await _db.AssignmentSubmissions.FirstOrDefaultAsync(s => s.AssignmentId == assignmentId && s.StudentId == user.Id);
        if (existing == null)
        {
            _db.AssignmentSubmissions.Add(new AssignmentSubmission
            {
                AssignmentId = assignmentId,
                StudentId = user.Id,
                FileName = saved.Value.fileName,
                StoredPath = saved.Value.path,
                SubmittedAt = DateTime.UtcNow,
                IsLate = late
            });
        }
        else
        {
            existing.FileName = saved.Value.fileName;
            existing.StoredPath = saved.Value.path;
            existing.SubmittedAt = DateTime.UtcNow;
            existing.IsLate = late;
        }
        await _db.SaveChangesAsync();
        await _activity.WriteAsync(user.Id, "Submit", assignment.Title);
        TempData["Success"] = late ? "Submitted late." : "Submitted.";
        return Redirect($"/Student/Class/{classId}?tab=work");
    }

    [HttpGet]
    public async Task<IActionResult> DownloadSubmission(int id)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        var submission = await _db.AssignmentSubmissions.Include(s => s.Assignment).FirstOrDefaultAsync(s => s.Id == id);
        if (submission?.Assignment == null) return NotFound();
        var teach = await _access.CanTeachAsync(user.Id, submission.Assignment.CourseClassId);
        if (!teach && submission.StudentId != user.Id) return NotFound();
        var path = Path.Combine(_env.ContentRootPath, submission.StoredPath);
        if (!System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, "application/octet-stream", submission.FileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitQuiz(int classId, int quizId)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        if (!await _db.Enrollments.AnyAsync(e => e.CourseClassId == classId && e.StudentId == user.Id))
            return RedirectToAction("Index", "Student");
        var quiz = await _db.Quizzes.Include(q => q.Questions).FirstOrDefaultAsync(q => q.Id == quizId && q.CourseClassId == classId);
        if (quiz == null) return Redirect($"/Student/Class/{classId}?tab=quiz");
        if (await _db.QuizAttempts.AnyAsync(a => a.QuizId == quizId && a.StudentId == user.Id))
        {
            TempData["Error"] = "You already submitted this quiz.";
            return Redirect($"/Student/Class/{classId}?tab=quiz");
        }
        if (DateTime.UtcNow > quiz.DueAt)
        {
            TempData["Error"] = "This quiz is closed.";
            return Redirect($"/Student/Class/{classId}?tab=quiz");
        }

        var score = 0;
        foreach (var question in quiz.Questions)
        {
            if (int.TryParse(Request.Form["q" + question.Id], out var choice) && choice == question.CorrectIndex)
                score++;
        }
        _db.QuizAttempts.Add(new QuizAttempt
        {
            QuizId = quizId,
            StudentId = user.Id,
            Score = score,
            Total = quiz.Questions.Count,
            SubmittedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = quiz.ScoresVisible ? $"Score {score}/{quiz.Questions.Count}." : "Quiz submitted. The score stays hidden until your teacher shares it.";
        return Redirect($"/Student/Class/{classId}?tab=quiz");
    }

    [HttpGet]
    public async Task<IActionResult> DownloadMaterial(int id)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();
        var material = await _db.Materials.FindAsync(id);
        if (material == null || string.IsNullOrWhiteSpace(material.StoredPath)) return NotFound();
        if (!await _access.CanOpenAsync(user.Id, material.CourseClassId, User.IsInRole("Admin"))) return NotFound();
        var path = Path.Combine(_env.ContentRootPath, material.StoredPath);
        if (!System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, "application/octet-stream", material.Title);
    }

    private async Task<ApplicationUser?> RequireOpen(int classId)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return null;
        return await _access.CanOpenAsync(user.Id, classId, User.IsInRole("Admin")) ? user : null;
    }

    private async Task<List<int>> VisibleClassIds(ApplicationUser user)
    {
        if (User.IsInRole("Admin"))
            return await _db.CourseClasses.Select(c => c.Id).ToListAsync();
        var taught = await _db.CourseClasses.Where(c => c.TeacherId == user.Id).Select(c => c.Id).ToListAsync();
        var helped = await _db.ClassAssistants.Where(a => a.UserId == user.Id).Select(a => a.CourseClassId).ToListAsync();
        var joined = await _db.Enrollments.Where(e => e.StudentId == user.Id).Select(e => e.CourseClassId).ToListAsync();
        return taught.Concat(helped).Concat(joined).Distinct().ToList();
    }

    private async Task<(string fileName, string path)?> SaveUpload(IFormFile file, string folder)
    {
        var name = Path.GetFileName(file.FileName);
        var ext = Path.GetExtension(name);
        if (file.Length <= 0 || file.Length > 8_000_000 || !AllowedExt.Contains(ext))
            return null;
        var stored = Path.Combine("App_Data", folder, Guid.NewGuid().ToString("N") + ext);
        var full = Path.Combine(_env.ContentRootPath, stored);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using var stream = System.IO.File.Create(full);
        await file.CopyToAsync(stream);
        return (name, stored);
    }

    private string ClassUrl(int classId) =>
        User.IsInRole("Admin") ? "/Admin" : User.IsInRole("Teacher") ? $"/Teacher/Class/{classId}" : $"/Student/Class/{classId}";

    private static DateTime CampusToday() => DateTime.UtcNow.AddHours(5);
}
