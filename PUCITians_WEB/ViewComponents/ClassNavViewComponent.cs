using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;

namespace PUCITians_WEB.ViewComponents;

public class ClassNavViewComponent(
    UserManager<ApplicationUser> userManager,
    IRepository<CourseClass> classes,
    IRepository<Enrollment> enrollments,
    ApplicationDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new ClassNavViewModel();
        var user = await userManager.GetUserAsync(HttpContext.User);
        if (user == null)
            return View(model);

        if (User.IsInRole("Admin"))
        {
            model.Role = "Admin";
            var all = (await classes.GetAllAsync()).OrderBy(c => c.Title).ToList();
            model.TotalClasses = all.Count;
            model.Classes = all.Take(8).Select(ToItem).ToList();
        }
        else if (User.IsInRole("Teacher"))
        {
            model.Role = "Teacher";
            var helped = await db.ClassAssistants.Where(a => a.UserId == user.Id).Select(a => a.CourseClassId).ToListAsync();
            model.Classes = (await classes.GetAllAsync())
                .Where(c => !c.IsArchived && (c.TeacherId == user.Id || helped.Contains(c.Id)))
                .OrderBy(c => c.Title)
                .Select(ToItem)
                .ToList();
        }
        else
        {
            model.Role = "Student";
            var joined = await enrollments.FindAsync(e => e.StudentId == user.Id);
            var ids = joined.Select(e => e.CourseClassId).ToHashSet();
            model.Classes = (await classes.GetAllAsync())
                .Where(c => ids.Contains(c.Id) && !c.IsArchived)
                .OrderBy(c => c.Title)
                .Select(ToItem)
                .ToList();
        }

        return View(model);
    }

    private static ClassListItem ToItem(CourseClass course) => new()
    {
        Id = course.Id,
        Title = course.Title,
        InviteCode = course.InviteCode
    };
}

public class ClassNavViewModel
{
    public string Role { get; set; } = "";
    public int TotalClasses { get; set; }
    public List<ClassListItem> Classes { get; set; } = new();
}
