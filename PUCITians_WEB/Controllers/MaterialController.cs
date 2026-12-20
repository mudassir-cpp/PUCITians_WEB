using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Controllers;

[Authorize(Policy = "PucitCampus")]
public class MaterialController : Controller
{
    private readonly IHostEnvironment _env;

    public MaterialController(IHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet("/Material")]
    public async Task<IActionResult> Index(string? path, string? q)
    {
        path = (path ?? "").Replace('\\', '/').Trim('/');
        q = (q ?? "").Trim();
        if (path.Contains("..", StringComparison.Ordinal))
            return NotFound();

        var catalog = await LoadAsync();
        if (q.Length >= 2)
        {
            var hits = catalog.Entries
                .Where(e => e.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || e.Path.Contains(q, StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Kind == "folder" ? 0 : 1)
                .ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
                .Take(40)
                .ToList();

            return View(new RepoBrowseViewModel
            {
                Path = path,
                Repo = catalog.Repo,
                Query = q,
                Folders = hits.Where(e => e.Kind == "folder").ToList(),
                Files = hits.Where(e => e.Kind == "file").ToList()
            });
        }
        var current = string.IsNullOrEmpty(path)
            ? null
            : catalog.Entries.FirstOrDefault(e => e.Path.Equals(path, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(path) && current == null)
            return NotFound();

        if (current?.Kind == "file")
            return Redirect(current.Url);

        var children = catalog.Entries
            .Where(e => e.Parent.Equals(path, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Kind == "folder" ? 0 : 1)
            .ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return View(new RepoBrowseViewModel
        {
            Path = path,
            Repo = catalog.Repo,
            Folders = children.Where(e => e.Kind == "folder").ToList(),
            Files = children.Where(e => e.Kind == "file").ToList()
        });
    }

    private async Task<RepoCatalog> LoadAsync()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Data", "RepoCatalog.json");
        if (!System.IO.File.Exists(file))
            file = Path.Combine(_env.ContentRootPath, "Data", "RepoCatalog.json");

        var catalog = JsonSerializer.Deserialize<RepoCatalog>(await System.IO.File.ReadAllTextAsync(file), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return catalog ?? throw new InvalidOperationException("Repo catalog is missing.");
    }
}
