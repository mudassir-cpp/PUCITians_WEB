using Dapper;
using Microsoft.Data.Sqlite;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Services;

public class DapperQueryService(IConfiguration config)
{
    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(config.GetConnectionString("DefaultConnection"));
        connection.Open();
        return connection;
    }

    public async Task<CampusCounts> GetCountsAsync()
    {
        await using var connection = Open();
        return await connection.QueryFirstOrDefaultAsync<CampusCounts>("""
            SELECT
                (SELECT COUNT(*) FROM CourseClasses) AS Classes,
                (SELECT COUNT(*) FROM Enrollments) AS Enrollments,
                (SELECT COUNT(*) FROM WikiPosts WHERE Status = 0) AS PendingWiki,
                (SELECT COUNT(*) FROM AspNetUsers) AS Users
            """) ?? new CampusCounts();
    }

    public async Task<IReadOnlyList<ClassEnrollmentRow>> GetClassSizesAsync()
    {
        await using var connection = Open();
        var rows = await connection.QueryAsync<ClassEnrollmentRow>("""
            SELECT c.Id AS Id, c.Title AS Title, COUNT(e.Id) AS Students
            FROM CourseClasses c
            LEFT JOIN Enrollments e ON e.CourseClassId = c.Id
            GROUP BY c.Id, c.Title
            ORDER BY c.Title
            """);
        return rows.ToList();
    }

    public async Task<int> MarkNotificationsReadAsync(string userId)
    {
        await using var connection = Open();
        return await connection.ExecuteAsync(
            "UPDATE AppNotifications SET IsRead = 1 WHERE UserId = @userId AND IsRead = 0",
            new { userId });
    }
}
