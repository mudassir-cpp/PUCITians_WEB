using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PUCITians_WEB.Models;

namespace PUCITians_WEB.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin"))
                return RedirectToAction("Index", "Admin");
            if (User.IsInRole("Teacher"))
                return RedirectToAction("Index", "Teacher");
            if (User.IsInRole("Student"))
                return RedirectToAction("Index", "Student");
        }

        var model = new LandingViewModel
        {
            Features = new List<string>
            {
                "Login with @pucit.edu.pk email",
                "Join classes with invite link",
                "Class materials and announcements",
                "Limited marksheet view",
                "Student wiki with admin approval"
            }
        };
        return View(model);
    }

    public IActionResult Denied()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
