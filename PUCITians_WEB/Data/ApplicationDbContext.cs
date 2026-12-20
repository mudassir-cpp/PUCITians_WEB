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
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<MarkColumn> MarkColumns => Set<MarkColumn>();
    public DbSet<MarkEntry> MarkEntries => Set<MarkEntry>();
    public DbSet<ClassAssistant> ClassAssistants => Set<ClassAssistant>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<AssignmentSubmission> AssignmentSubmissions => Set<AssignmentSubmission>();
    public DbSet<AttendanceMark> AttendanceMarks => Set<AttendanceMark>();
    public DbSet<AnnouncementComment> AnnouncementComments => Set<AnnouncementComment>();
    public DbSet<AnnouncementRead> AnnouncementReads => Set<AnnouncementRead>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<CampusNotice> CampusNotices => Set<CampusNotice>();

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

        builder.Entity<Material>(e =>
        {
            e.HasIndex(x => x.Code);
            e.HasOne(x => x.CourseClass)
                .WithMany(c => c.Materials)
                .HasForeignKey(x => x.CourseClassId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MarkColumn>(e =>
        {
            e.HasOne(x => x.CourseClass)
                .WithMany(c => c.MarkColumns)
                .HasForeignKey(x => x.CourseClassId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MarkEntry>(e =>
        {
            e.HasIndex(x => new { x.MarkColumnId, x.StudentId }).IsUnique();
            e.Property(x => x.Score).HasPrecision(6, 2);
            e.HasOne(x => x.MarkColumn)
                .WithMany(c => c.Entries)
                .HasForeignKey(x => x.MarkColumnId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Student)
                .WithMany()
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ClassAssistant>(e =>
        {
            e.HasIndex(x => new { x.CourseClassId, x.UserId }).IsUnique();
            e.HasOne(x => x.CourseClass).WithMany().HasForeignKey(x => x.CourseClassId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Assignment>(e =>
        {
            e.HasOne(x => x.CourseClass).WithMany().HasForeignKey(x => x.CourseClassId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AssignmentSubmission>(e =>
        {
            e.HasIndex(x => new { x.AssignmentId, x.StudentId }).IsUnique();
            e.HasOne(x => x.Assignment).WithMany(a => a.Submissions).HasForeignKey(x => x.AssignmentId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AttendanceMark>(e =>
        {
            e.HasIndex(x => new { x.CourseClassId, x.StudentId, x.Day }).IsUnique();
        });

        builder.Entity<AnnouncementComment>(e =>
        {
            e.HasOne(x => x.Announcement).WithMany().HasForeignKey(x => x.AnnouncementId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AnnouncementRead>(e =>
        {
            e.HasIndex(x => new { x.AnnouncementId, x.UserId }).IsUnique();
        });

        builder.Entity<Quiz>(e =>
        {
            e.HasMany(x => x.Questions).WithOne(x => x.Quiz).HasForeignKey(x => x.QuizId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<QuizAttempt>(e =>
        {
            e.HasIndex(x => new { x.QuizId, x.StudentId }).IsUnique();
        });

        builder.Entity<ChatMessage>(e =>
        {
            e.HasOne(x => x.Author).WithMany().HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
