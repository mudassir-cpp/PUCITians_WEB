using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Services;

public class ClassBoardService(ApplicationDbContext db, UserManager<ApplicationUser> users, ClassAccess access)
{
    public async Task FillAsync(ClassPageViewModel page, ApplicationUser user, bool teacherView)
    {
        page.CanTeach = teacherView || await access.CanTeachAsync(user.Id, page.Id);

        var announcements = await db.Announcements.Where(a => a.CourseClassId == page.Id).ToListAsync();
        var ids = announcements.Select(a => a.Id).ToList();
        var comments = await db.AnnouncementComments.Where(c => ids.Contains(c.AnnouncementId)).ToListAsync();
        var reads = await db.AnnouncementReads.Where(r => ids.Contains(r.AnnouncementId)).ToListAsync();

        if (!teacherView)
        {
            foreach (var announcement in announcements)
            {
                if (reads.Any(r => r.AnnouncementId == announcement.Id && r.UserId == user.Id))
                    continue;
                db.AnnouncementReads.Add(new AnnouncementRead
                {
                    AnnouncementId = announcement.Id,
                    UserId = user.Id,
                    ReadAt = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync();
            reads = await db.AnnouncementReads.Where(r => ids.Contains(r.AnnouncementId)).ToListAsync();
        }

        var authors = await users.Users.Where(u => comments.Select(c => c.AuthorId).Contains(u.Id)).ToListAsync();
        page.Announcements = announcements
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.CreatedAt)
            .Select(a => new AnnouncementItem
            {
                Id = a.Id,
                Title = a.Title,
                Body = a.Body,
                CreatedAt = a.CreatedAt,
                IsPinned = a.IsPinned,
                ReadCount = reads.Count(r => r.AnnouncementId == a.Id),
                Comments = comments.Where(c => c.AnnouncementId == a.Id).OrderBy(c => c.CreatedAt).Select(c => new CommentItem
                {
                    Author = authors.FirstOrDefault(u => u.Id == c.AuthorId)?.FullName ?? "Classmate",
                    Body = c.Body,
                    CreatedAt = c.CreatedAt
                }).ToList()
            }).ToList();

        var assignments = await db.Assignments.Include(a => a.Submissions).Where(a => a.CourseClassId == page.Id).OrderBy(a => a.DueAt).ToListAsync();
        var students = await users.Users.ToListAsync();
        page.Assignments = assignments.Select(a =>
        {
            var mine = a.Submissions.FirstOrDefault(s => s.StudentId == user.Id);
            var closed = DateTime.UtcNow > a.DueAt && !a.AllowLate;
            return new AssignmentItem
            {
                Id = a.Id,
                Title = a.Title,
                Details = a.Details,
                DueAt = a.DueAt,
                AllowLate = a.AllowLate,
                Closed = closed,
                MyFile = mine?.FileName,
                MyLate = mine?.IsLate ?? false,
                Submissions = teacherView
                    ? a.Submissions.Select(s => new SubmissionItem
                    {
                        Id = s.Id,
                        Student = students.FirstOrDefault(u => u.Id == s.StudentId)?.FullName ?? "Student",
                        FileName = s.FileName,
                        SubmittedAt = s.SubmittedAt,
                        IsLate = s.IsLate
                    }).ToList()
                    : []
            };
        }).ToList();

        var marks = await db.AttendanceMarks.Where(m => m.CourseClassId == page.Id).OrderByDescending(m => m.Day).ToListAsync();
        page.Attendance = marks
            .Where(m => teacherView || m.StudentId == user.Id)
            .Select(m => new AttendanceItem
            {
                Day = m.Day,
                Present = m.Present,
                StudentId = m.StudentId,
                Student = students.FirstOrDefault(u => u.Id == m.StudentId)?.FullName ?? ""
            }).ToList();

        var quizzes = await db.Quizzes.Include(q => q.Questions).Where(q => q.CourseClassId == page.Id).ToListAsync();
        var attempts = await db.QuizAttempts.Where(a => quizzes.Select(q => q.Id).Contains(a.QuizId)).ToListAsync();
        page.Quizzes = quizzes.Select(q =>
        {
            var mine = attempts.FirstOrDefault(a => a.QuizId == q.Id && a.StudentId == user.Id);
            var showScore = teacherView || q.ScoresVisible;
            return new QuizItem
            {
                Id = q.Id,
                Title = q.Title,
                DueAt = q.DueAt,
                ScoresVisible = q.ScoresVisible,
                Submitted = mine != null,
                MyScore = showScore ? mine?.Score : null,
                MyTotal = showScore ? mine?.Total : null,
                Questions = q.Questions.Select(question => new QuizQuestionItem
                {
                    Id = question.Id,
                    Prompt = question.Prompt,
                    OptionA = question.OptionA,
                    OptionB = question.OptionB,
                    OptionC = question.OptionC,
                    OptionD = question.OptionD
                }).ToList()
            };
        }).ToList();

        var chat = await db.ChatMessages.Where(m => m.CourseClassId == page.Id).OrderByDescending(m => m.CreatedAt).Take(40).ToListAsync();
        page.Chat = chat.OrderBy(m => m.CreatedAt).Select(m => new ChatItem
        {
            Author = students.FirstOrDefault(u => u.Id == m.AuthorId)?.FullName ?? "Classmate",
            Body = m.Body,
            CreatedAt = m.CreatedAt
        }).ToList();

        var assistants = await db.ClassAssistants.Where(a => a.CourseClassId == page.Id).ToListAsync();
        page.Assistants = assistants.Select(a => students.FirstOrDefault(u => u.Id == a.UserId)?.FullName ?? "TA").ToList();

        var visible = page.VisibleMarks.Where(m => m.Score != null).ToList();
        page.GradeCount = visible.Count;
        page.GradeTotal = visible.Count == 0 ? null : visible.Sum(m => m.Score);
    }
}
