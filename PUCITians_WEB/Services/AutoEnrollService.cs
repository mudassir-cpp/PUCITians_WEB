using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Services;

public class AutoEnrollService(ApplicationDbContext db, IMemoryCache cache)
{
    public async Task<int> EnrollAsync(ApplicationUser user)
    {
        if (!RollNumber.TryParse(user.RollNumber, user.Email, out var roll))
            return 0;

        var classes = await db.CourseClasses
            .Where(c => !c.IsArchived && c.Program == roll.Program && c.Batch == roll.Batch && (c.Section == roll.Section || c.Section == "B"))
            .Select(c => c.Id)
            .ToListAsync();

        if (classes.Count == 0)
            return 0;

        var joined = await db.Enrollments
            .Where(e => e.StudentId == user.Id)
            .Select(e => e.CourseClassId)
            .ToListAsync();

        var added = 0;
        foreach (var classId in classes.Except(joined))
        {
            db.Enrollments.Add(new Enrollment
            {
                CourseClassId = classId,
                StudentId = user.Id,
                JoinedAt = DateTime.UtcNow
            });
            added++;
        }

        if (added == 0)
            return 0;

        await db.SaveChangesAsync();
        cache.Remove(CacheKeys.CampusStats);
        cache.Remove(CacheKeys.ClassSizes);
        return added;
    }
}
