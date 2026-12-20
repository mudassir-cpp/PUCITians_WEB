using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Services;

public class ClassAccess(ApplicationDbContext db)
{
    public Task<bool> CanTeachAsync(string userId, int classId) =>
        db.CourseClasses.AnyAsync(c => c.Id == classId && c.TeacherId == userId)
            .ContinueWith(async owned => await owned || await db.ClassAssistants.AnyAsync(a => a.CourseClassId == classId && a.UserId == userId))
            .Unwrap();

    public async Task<bool> CanOpenAsync(string userId, int classId, bool isAdmin)
    {
        if (isAdmin)
            return await db.CourseClasses.AnyAsync(c => c.Id == classId);
        if (await CanTeachAsync(userId, classId))
            return true;
        return await db.Enrollments.AnyAsync(e => e.CourseClassId == classId && e.StudentId == userId);
    }
}

public class ActivityWriter(ApplicationDbContext db)
{
    public async Task WriteAsync(string userId, string action, string detail)
    {
        db.ActivityLogs.Add(new ActivityLog
        {
            UserId = userId,
            Action = action,
            Detail = detail.Length > 300 ? detail[..300] : detail,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }
}
