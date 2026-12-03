using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;

namespace PUCITians_WEB.ViewComponents;

public class NotificationBellViewComponent(
    IRepository<AppNotification> notifications,
    UserManager<ApplicationUser> userManager) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = await userManager.GetUserAsync(HttpContext.User);
        if (user == null)
            return View(new NotificationBellViewModel());

        var unread = (await notifications.FindAsync(n => n.UserId == user.Id && !n.IsRead))
            .OrderByDescending(n => n.CreatedAt)
            .Take(5)
            .ToList();

        return View(new NotificationBellViewModel
        {
            UnreadCount = unread.Count,
            Items = unread
        });
    }
}

public class NotificationBellViewModel
{
    public int UnreadCount { get; set; }
    public List<AppNotification> Items { get; set; } = new();
}
