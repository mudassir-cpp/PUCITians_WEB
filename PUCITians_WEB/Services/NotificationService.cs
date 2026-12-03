using Microsoft.AspNetCore.SignalR;
using PUCITians_WEB.Hubs;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;

namespace PUCITians_WEB.Services;

public class NotificationService(
    IRepository<AppNotification> notifications,
    IHubContext<NotificationHub> hub)
{
    public async Task NotifyAsync(string userId, string message, string? link = null)
    {
        var notification = new AppNotification
        {
            UserId = userId,
            Message = message,
            Link = link,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await notifications.AddAsync(notification);
        await notifications.SaveChangesAsync();

        await hub.Clients.Group(userId).SendAsync("ReceiveNotification", new
        {
            id = notification.Id,
            message = notification.Message,
            link = notification.Link,
            createdAt = notification.CreatedAt
        });
    }

    public async Task NotifyManyAsync(IEnumerable<string> userIds, string message, string? link = null)
    {
        foreach (var userId in userIds.Distinct())
            await NotifyAsync(userId, message, link);
    }
}
