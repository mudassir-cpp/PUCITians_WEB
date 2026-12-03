using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<CourseClass> CourseClasses => Set<CourseClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<WikiPost> WikiPosts => Set<WikiPost>();
    public DbSet<AppNotification> AppNotifications => Set<AppNotification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CourseClass>(e =>
        {
            e.HasIndex(x => x.InviteCode).IsUnique();
            e.HasOne(x => x.Teacher)
                .WithMany()
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Enrollment>(e =>
        {
            e.HasIndex(x => new { x.CourseClassId, x.StudentId }).IsUnique();
            e.HasOne(x => x.CourseClass)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(x => x.CourseClassId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Announcement>(e =>
        {
            e.HasOne(x => x.CourseClass)
                .WithMany(c => c.Announcements)
                .HasForeignKey(x => x.CourseClassId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<WikiPost>(e =>
        {
            e.HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AppNotification>(e =>
        {
            e.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.UserId, x.IsRead });
        });
    }
}
