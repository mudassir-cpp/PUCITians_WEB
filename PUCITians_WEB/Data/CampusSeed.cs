using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Data;

public static class CampusSeed
{
    public const string DemoPassword = "Password@123";

    private static readonly string[] OldDemoCodes =
    [
        "WEB2026", "SE2026", "DB2026", "WEBLAB26", "CN2026", "CNLAB26", "DBLAB26", "OS2026", "SC2026"
    ];

    public static async Task RunAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var env = services.GetRequiredService<IHostEnvironment>();

        foreach (var role in new[] { "Student", "Teacher", "Admin" })
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));
        }

        await EnsureUser(users, "admin@pucit.edu.pk", "ADMIN", "", "Admin");
        await EnsureUser(users, "coordinator@pucit.edu.pk", "Bilal Ahmed", "", "Admin");
        var student = await EnsureUser(users, "student@pucit.edu.pk", "Mudassir Ashraf", "BSEF24M015", "Student");

        foreach (var existing in users.Users.ToList())
            await EnsureCampusClaim(users, existing);

        var catalogPath = Path.Combine(env.ContentRootPath, "Data", "Fall2026Classes.json");
        var catalog = JsonSerializer.Deserialize<List<ClassSeed>>(await File.ReadAllTextAsync(catalogPath), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];

        var usedInvites = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in catalog)
        {
            var teacher = await EnsureUser(users, EmailFor(item.Teacher), item.Teacher, "", "Teacher");
            var invite = UniqueInvite(item, usedInvites);
            await EnsureClass(db, item.Title, invite, teacher.Id, item.Program, item.Batch, item.Section);
        }

        var oldClasses = await db.CourseClasses.Where(c => OldDemoCodes.Contains(c.InviteCode)).ToListAsync();
        if (oldClasses.Count > 0)
        {
            db.CourseClasses.RemoveRange(oldClasses);
            await db.SaveChangesAsync();
        }

        await AttachStudyMaterials(db);
        await SeedSchedule(db);
        await SeedClassroom(db, student.Id);

        await Wiki(db, student.Id, "How to set up Expo for labs", "Install Node, then create an Expo app with npx create-expo-app.", WikiStatus.Pending);
        await Wiki(db, student.Id, "How roll numbers join classes", "A roll number such as BSEF24M015 joins the Fall 2024 Software Engineering morning classes after login.", WikiStatus.Approved);
    }

    public static string EmailFor(string teacher)
    {
        var slug = Regex.Replace(teacher.ToLowerInvariant(), @"[^a-z0-9]+", ".").Trim('.');
        return $"{slug}@pucit.edu.pk";
    }

    private static string UniqueInvite(ClassSeed item, HashSet<string> used)
    {
        var slug = new string(item.Title.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
        var prefix = $"{item.Program}{item.Batch}{item.Section}-";
        var room = 32 - prefix.Length;
        if (slug.Length > room)
            slug = slug[..room];

        var invite = prefix + slug;
        var n = 2;
        while (!used.Add(invite))
        {
            var suffix = n.ToString();
            var trimmed = slug.Length + suffix.Length > room ? slug[..(room - suffix.Length)] : slug;
            invite = prefix + trimmed + suffix;
            n++;
        }

        return invite;
    }

    private static async Task<ApplicationUser> EnsureUser(
        UserManager<ApplicationUser> users,
        string email,
        string name,
        string roll,
        string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = name,
                RollNumber = roll
            };

            var created = await users.CreateAsync(user, DemoPassword);
            if (!created.Succeeded)
                throw new InvalidOperationException(string.Join(" ", created.Errors.Select(e => e.Description)));
        }
        else
        {
            user.FullName = name;
            if (!string.IsNullOrWhiteSpace(roll))
                user.RollNumber = roll;
            await users.UpdateAsync(user);
        }

        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);

        await EnsureCampusClaim(users, user);
        return user;
    }

    private static async Task EnsureCampusClaim(UserManager<ApplicationUser> users, ApplicationUser user)
    {
        var claims = await users.GetClaimsAsync(user);
        if (claims.Any(c => c.Type == "Campus" && c.Value == "PUCIT"))
            return;

        await users.AddClaimAsync(user, new Claim("Campus", "PUCIT"));
    }

    private static async Task EnsureClass(
        ApplicationDbContext db,
        string title,
        string invite,
        string teacherId,
        string program,
        int batch,
        string section)
    {
        var course = await db.CourseClasses.FirstOrDefaultAsync(c => c.InviteCode == invite);
        if (course == null)
        {
            db.CourseClasses.Add(new CourseClass
            {
                Title = title,
                InviteCode = invite,
                TeacherId = teacherId,
                Program = program,
                Batch = batch,
                Section = section,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            course.Title = title;
            course.TeacherId = teacherId;
            course.Program = program;
            course.Batch = batch;
            course.Section = section;
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedSchedule(ApplicationDbContext db)
    {
        var times = new[] { "08:30", "10:00", "11:30", "13:30", "15:00" };
        var classes = await db.CourseClasses.OrderBy(c => c.Id).ToListAsync();
        var changed = false;
        foreach (var course in classes)
        {
            if (course.MeetDay != 0 && !string.IsNullOrWhiteSpace(course.MeetTime))
                continue;
            course.MeetDay = 1 + (course.Id % 6);
            course.MeetTime = times[course.Id % times.Length];
            changed = true;
        }

        if (changed)
            await db.SaveChangesAsync();
    }

    private static async Task SeedClassroom(ApplicationDbContext db, string studentId)
    {
        var course = await db.CourseClasses.FirstOrDefaultAsync(c =>
            c.Title == "Web Technologies" && c.Program == "SE" && c.Batch == 24 && c.Section == "B");
        course ??= await db.Enrollments
            .Where(e => e.StudentId == studentId)
            .Join(db.CourseClasses, e => e.CourseClassId, c => c.Id, (e, c) => c)
            .FirstOrDefaultAsync(c => c.Title == "Web Technologies");
        if (course == null)
            return;

        if (!await db.Assignments.AnyAsync(a => a.CourseClassId == course.Id))
        {
            db.Assignments.Add(new Assignment
            {
                CourseClassId = course.Id,
                Title = "Lab 4: responsive page",
                Details = "Submit the HTML and CSS for the class page.",
                DueAt = DateTime.UtcNow.AddDays(5),
                CreatedAt = DateTime.UtcNow
            });
        }

        if (!await db.Quizzes.AnyAsync(q => q.CourseClassId == course.Id))
        {
            var quiz = new Quiz
            {
                CourseClassId = course.Id,
                Title = "HTML basics",
                DueAt = DateTime.UtcNow.AddDays(4)
            };
            quiz.Questions.Add(new QuizQuestion
            {
                Prompt = "Which tag starts a paragraph?",
                OptionA = "<p>",
                OptionB = "<h1>",
                OptionC = "<div>",
                OptionD = "<br>",
                CorrectIndex = 0
            });
            db.Quizzes.Add(quiz);
        }

        await db.SaveChangesAsync();
    }

    private static async Task AttachStudyMaterials(ApplicationDbContext db)
    {
        var catalog = await LoadRepoCatalog();
        var stale = await db.Materials
            .Where(m => m.Code != ""
                || m.Url.StartsWith("/Material/Open/")
                || m.Title == "Study material"
                || m.Title == "Course folder"
                || m.Title == "All repo folders")
            .ToListAsync();
        if (stale.Count > 0)
            db.Materials.RemoveRange(stale);

        var folders = catalog.Entries
            .Where(e => e.Kind == "folder")
            .Select(e => e.Path)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var classes = await db.CourseClasses.ToListAsync();
        foreach (var course in classes)
        {
            db.Materials.Add(new Material
            {
                CourseClassId = course.Id,
                Title = "All repo folders",
                Url = "/Material",
                Kind = "Folder",
                CreatedAt = DateTime.UtcNow
            });

            if (catalog.Titles.TryGetValue(course.Title, out var folder) && folders.Contains(folder))
            {
                db.Materials.Add(new Material
                {
                    CourseClassId = course.Id,
                    Title = folder,
                    Url = "/Material?path=" + Uri.EscapeDataString(folder),
                    Kind = "Folder",
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task<RepoCatalog> LoadRepoCatalog()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "RepoCatalog.json");
        if (!File.Exists(path))
            path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "RepoCatalog.json");

        var catalog = JsonSerializer.Deserialize<RepoCatalog>(await File.ReadAllTextAsync(path), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return catalog ?? throw new InvalidOperationException("Repo catalog is missing.");
    }

    private static async Task Wiki(ApplicationDbContext db, string authorId, string title, string body, WikiStatus status)
    {
        var post = await db.WikiPosts.FirstOrDefaultAsync(w => w.Title == title);
        if (post != null)
            return;

        db.WikiPosts.Add(new WikiPost
        {
            Title = title,
            Body = body,
            AuthorId = authorId,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            ReviewedAt = status == WikiStatus.Pending ? null : DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }

    private sealed class ClassSeed
    {
        public string Title { get; set; } = "";
        public string Program { get; set; } = "";
        public int Batch { get; set; }
        public string Section { get; set; } = "";
        public string Teacher { get; set; } = "";
    }

}
