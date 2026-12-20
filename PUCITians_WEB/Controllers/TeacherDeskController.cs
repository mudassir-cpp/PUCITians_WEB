using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Policy = "PucitCampus")]
public class TeacherDeskController : Controller
{
    private static readonly HashSet<string> AllowedExt = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".zip", ".png", ".jpg", ".jpeg", ".txt"
    };

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ClassAccess _access;
    private readonly ActivityWriter _activity;
    private readonly IHostEnvironment _env;

    public TeacherDeskController(ApplicationDbContext db, UserManager<ApplicationUser> users, ClassAccess access, ActivityWriter activity, IHostEnvironment env)
    {
        _db = db;
        _users = users;
        _access = access;
        _activity = activity;
        _env = env;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAssignment(int classId, string title, string details, DateTime dueAt)
    {
        var user = await Teach(classId);
        if (user == null) return RedirectToAction("Index", "Teacher");
        if (!string.IsNullOrWhiteSpace(title))
        {
            _db.Assignments.Add(new Assignment
            {
                CourseClassId = classId,
                Title = title.Trim(),
                Details = details?.Trim() ?? "",
                DueAt = CampusToUtc(dueAt),
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }
        return Redirect($"/Teacher/Class/{classId}?tab=work");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLate(int classId, int assignmentId)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        var assignment = await _db.Assignments.FirstOrDefaultAsync(a => a.Id == assignmentId && a.CourseClassId == classId);
        if (assignment != null)
        {
            assignment.AllowLate = !assignment.AllowLate;
            await _db.SaveChangesAsync();
        }
        return Redirect($"/Teacher/Class/{classId}?tab=work");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadMaterial(int classId, string title, IFormFile? file)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        if (file == null || string.IsNullOrWhiteSpace(title))
        {
            TempData["Error"] = "Add a title and a file.";
            return Redirect($"/Teacher/Class/{classId}?tab=work");
        }
        var name = Path.GetFileName(file.FileName);
        var ext = Path.GetExtension(name);
        if (file.Length <= 0 || file.Length > 8_000_000 || !AllowedExt.Contains(ext))
        {
            TempData["Error"] = "Use a PDF, Office, zip, image, or text file under 8 MB.";
            return Redirect($"/Teacher/Class/{classId}?tab=work");
        }
        var stored = Path.Combine("App_Data", "uploads", Guid.NewGuid().ToString("N") + ext);
        var full = Path.Combine(_env.ContentRootPath, stored);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using (var stream = System.IO.File.Create(full))
            await file.CopyToAsync(stream);

        var material = new Material
        {
            CourseClassId = classId,
            Title = title.Trim(),
            Kind = "File",
            StoredPath = stored,
            Url = "/Campus/DownloadMaterial/0",
            CreatedAt = DateTime.UtcNow
        };
        _db.Materials.Add(material);
        await _db.SaveChangesAsync();
        material.Url = "/Campus/DownloadMaterial/" + material.Id;
        await _db.SaveChangesAsync();
        TempData["Success"] = "File added.";
        return Redirect($"/Teacher/Class/{classId}?tab=work");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAttendance(int classId, DateTime day)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        var date = day.Date;
        var students = await _db.Enrollments.Where(e => e.CourseClassId == classId).Select(e => e.StudentId).ToListAsync();
        foreach (var studentId in students)
        {
            var present = Request.Form["present_" + studentId] == "on";
            var mark = await _db.AttendanceMarks.FirstOrDefaultAsync(m => m.CourseClassId == classId && m.StudentId == studentId && m.Day == date);
            if (mark == null)
                _db.AttendanceMarks.Add(new AttendanceMark { CourseClassId = classId, StudentId = studentId, Day = date, Present = present });
            else
                mark.Present = present;
        }
        await _db.SaveChangesAsync();
        TempData["Success"] = "Attendance saved.";
        return Redirect($"/Teacher/Class/{classId}?tab=attend");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddQuiz(int classId, string title, DateTime dueAt, string prompt, string optionA, string optionB, string optionC, string optionD, int correctIndex)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(prompt))
            return Redirect($"/Teacher/Class/{classId}?tab=quiz");
        var quiz = new Quiz
        {
            CourseClassId = classId,
            Title = title.Trim(),
            DueAt = CampusToUtc(dueAt)
        };
        quiz.Questions.Add(new QuizQuestion
        {
            Prompt = prompt.Trim(),
            OptionA = optionA ?? "",
            OptionB = optionB ?? "",
            OptionC = optionC ?? "",
            OptionD = optionD ?? "",
            CorrectIndex = Math.Clamp(correctIndex, 0, 3)
        });
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync();
        return Redirect($"/Teacher/Class/{classId}?tab=quiz");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ShareQuiz(int classId, int quizId)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        var quiz = await _db.Quizzes.FirstOrDefaultAsync(q => q.Id == quizId && q.CourseClassId == classId);
        if (quiz != null)
        {
            quiz.ScoresVisible = !quiz.ScoresVisible;
            await _db.SaveChangesAsync();
        }
        return Redirect($"/Teacher/Class/{classId}?tab=quiz");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pin(int classId, int announcementId)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        var post = await _db.Announcements.FirstOrDefaultAsync(a => a.Id == announcementId && a.CourseClassId == classId);
        if (post != null)
        {
            var pinned = await _db.Announcements.Where(a => a.CourseClassId == classId && a.IsPinned).ToListAsync();
            foreach (var item in pinned) item.IsPinned = false;
            post.IsPinned = true;
            await _db.SaveChangesAsync();
        }
        return Redirect($"/Teacher/Class/{classId}?tab=stream");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAssistant(int classId, string email)
    {
        var user = await _users.GetUserAsync(User);
        var course = await _db.CourseClasses.FindAsync(classId);
        if (user == null || course == null || course.TeacherId != user.Id)
        {
            TempData["Error"] = "Only the class teacher can add a TA.";
            return Redirect($"/Teacher/Class/{classId}?tab=people");
        }
        var ta = await _users.FindByEmailAsync(email?.Trim() ?? "");
        if (ta == null)
        {
            TempData["Error"] = "No account uses that email.";
            return Redirect($"/Teacher/Class/{classId}?tab=people");
        }
        if (!await _db.ClassAssistants.AnyAsync(a => a.CourseClassId == classId && a.UserId == ta.Id))
        {
            _db.ClassAssistants.Add(new ClassAssistant { CourseClassId = classId, UserId = ta.Id });
            await _db.SaveChangesAsync();
        }
        TempData["Success"] = "TA added.";
        return Redirect($"/Teacher/Class/{classId}?tab=people");
    }

    [HttpGet]
    public async Task<IActionResult> ExportMarks(int classId)
    {
        if (await Teach(classId) == null) return RedirectToAction("Index", "Teacher");
        var course = await _db.CourseClasses.FindAsync(classId);
        var columns = await _db.MarkColumns.Where(c => c.CourseClassId == classId).ToListAsync();
        var enrollments = await _db.Enrollments.Where(e => e.CourseClassId == classId).ToListAsync();
        var csv = new StringBuilder();
        csv.Append("Student,Roll");
        foreach (var column in columns) csv.Append(',').Append(column.Name.Replace(',', ' '));
        csv.AppendLine();
        foreach (var enrollment in enrollments)
        {
            var student = await _users.FindByIdAsync(enrollment.StudentId);
            csv.Append((student?.FullName ?? "").Replace(',', ' ')).Append(',').Append(student?.RollNumber ?? "");
            foreach (var column in columns)
            {
                var entry = await _db.MarkEntries.FirstOrDefaultAsync(e => e.MarkColumnId == column.Id && e.StudentId == enrollment.StudentId);
                csv.Append(',').Append(entry == null ? "" : entry.Score.ToString("0.##"));
            }
            csv.AppendLine();
        }
        var user = await _users.GetUserAsync(User);
        if (user != null) await _activity.WriteAsync(user.Id, "Export", course?.Title ?? "marks");
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "marks.csv");
    }

    private static DateTime CampusToUtc(DateTime local) =>
        DateTime.SpecifyKind(local, DateTimeKind.Utc).AddHours(-5);

    private async Task<ApplicationUser?> Teach(int classId)
    {
        var user = await _users.GetUserAsync(User);
        if (user == null) return null;
        return await _access.CanTeachAsync(user.Id, classId) ? user : null;
    }
}
