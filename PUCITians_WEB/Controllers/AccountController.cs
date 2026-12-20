using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PUCITians_WEB.Models;
using PUCITians_WEB.Services;

namespace PUCITians_WEB.Controllers;

public class AccountController : Controller
{
    private const string RememberEmailCookie = "pucit_email";
    private static readonly string[] Roles = ["Student", "Teacher", "Admin"];

    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AutoEnrollService _autoEnroll;
    private readonly ActivityWriter _activity;
    private readonly IHostEnvironment _env;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        AutoEnrollService autoEnroll,
        ActivityWriter activity,
        IHostEnvironment env)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _autoEnroll = autoEnroll;
        _activity = activity;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Login()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
            return await RedirectToRole(user);

        var model = new LoginViewModel();
        if (Request.Cookies.TryGetValue(RememberEmailCookie, out var email) && !string.IsNullOrWhiteSpace(email))
        {
            model.Email = email;
            model.RememberEmail = true;
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
            return RedirectToAction("Index", "Home");

        if (model.RememberEmail)
        {
            Response.Cookies.Append(RememberEmailCookie, model.Email, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(14),
                HttpOnly = true,
                IsEssential = true
            });
        }
        else
        {
            Response.Cookies.Delete(RememberEmailCookie);
        }

        await StoreSessionAsync(user);
        await EnrollStudentAsync(user);
        await _activity.WriteAsync(user.Id, "Login", user.Email ?? "");
        return await RedirectToRole(user);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var roles = await _userManager.GetRolesAsync(user);
        return View(new ProfileViewModel
        {
            FullName = user.FullName ?? "",
            Email = user.Email ?? "",
            RollNumber = user.RollNumber ?? "",
            Role = roles.FirstOrDefault() ?? ""
        });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Enter your current password and a new password.";
            return RedirectToAction(nameof(Profile));
        }

        var changed = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!changed.Succeeded)
        {
            TempData["Error"] = string.Join(" ", changed.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Profile));
        }

        await _signInManager.RefreshSignInAsync(user);
        await _activity.WriteAsync(user.Id, "Password", "Changed password");
        TempData["Success"] = "Password updated.";
        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user != null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action(nameof(ResetPassword), "Account", new { email = user.Email, token }, Request.Scheme);
            if (_env.IsDevelopment())
                ViewBag.ResetLink = link;
        }

        ViewBag.Sent = true;
        return View(model);
    }

    [HttpGet]
    public IActionResult ResetPassword(string email, string token)
    {
        return View(new ResetPasswordViewModel { Email = email ?? "", Token = token ?? "" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "That reset link is not valid.");
            return View(model);
        }

        var reset = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        if (!reset.Succeeded)
        {
            foreach (var error in reset.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        TempData["Success"] = "Password reset. Sign in with the new password.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
            return await RedirectToRole(user);

        return View(new RegisterViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (!model.Email.EndsWith("@pucit.edu.pk", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.Email), "Use your @pucit.edu.pk email.");
            return View(model);
        }

        if (!Roles.Contains(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Pick a role.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true,
            FullName = model.FullName,
            RollNumber = model.RollNumber
        };

        var created = await _userManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            foreach (var error in created.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);
        await _userManager.AddClaimAsync(user, new Claim("Campus", "PUCIT"));
        await _signInManager.SignInAsync(user, false);
        await StoreSessionAsync(user);
        await EnrollStudentAsync(user);
        return await RedirectToRole(user);
    }

    private async Task EnrollStudentAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, "Student"))
            await _autoEnroll.EnrollAsync(user);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private async Task StoreSessionAsync(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        HttpContext.Session.SetString("FullName", user.FullName ?? user.Email ?? "");
        HttpContext.Session.SetString("Role", roles.FirstOrDefault() ?? "");
    }

    private async Task<IActionResult> RedirectToRole(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, "Admin"))
            return RedirectToAction("Index", "Admin");
        if (await _userManager.IsInRoleAsync(user, "Teacher"))
            return RedirectToAction("Index", "Teacher");
        return RedirectToAction("Index", "Student");
    }
}
