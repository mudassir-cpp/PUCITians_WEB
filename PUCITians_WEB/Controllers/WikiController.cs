using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

[Authorize(Policy = "PucitCampus")]
public class WikiController : Controller
{
    private readonly IRepository<WikiPost> _wiki;
    private readonly IMemoryCache _cache;
    private readonly UserManager<ApplicationUser> _users;

    public WikiController(IRepository<WikiPost> wiki, IMemoryCache cache, UserManager<ApplicationUser> users)
    {
        _wiki = wiki;
        _cache = cache;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        if (!_cache.TryGetValue(CacheKeys.WikiApproved, out List<WikiListItem>? posts) || posts == null)
        {
            var approved = await _wiki.FindAsync(w => w.Status == WikiStatus.Approved);
            posts = approved
                .OrderByDescending(w => w.ReviewedAt ?? w.CreatedAt)
                .Select(w => new WikiListItem
                {
                    Id = w.Id,
                    Title = w.Title,
                    Status = "Approved",
                    Body = w.Body
                })
                .ToList();

            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromSeconds(30));
            _cache.Set(CacheKeys.WikiApproved, posts, cacheEntryOptions);
        }

        var mine = new List<WikiListItem>();
        if (User.IsInRole("Student"))
        {
            var user = await _users.GetUserAsync(User);
            if (user != null)
            {
                mine = (await _wiki.FindAsync(w => w.AuthorId == user.Id))
                    .OrderByDescending(w => w.CreatedAt)
                    .Select(w => new WikiListItem
                    {
                        Id = w.Id,
                        Title = w.Title,
                        Status = w.Status.ToString(),
                        Body = w.Body
                    })
                    .ToList();
            }
        }

        ViewBag.MyPosts = mine;
        if (User.IsInRole("Admin"))
        {
            ViewBag.PendingPosts = (await _wiki.FindAsync(w => w.Status == WikiStatus.Pending))
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => new WikiListItem
                {
                    Id = w.Id,
                    Title = w.Title,
                    Status = "Pending",
                    Body = w.Body
                })
                .ToList();
        }
        return View(posts);
    }
}
