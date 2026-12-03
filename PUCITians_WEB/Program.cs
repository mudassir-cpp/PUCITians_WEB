using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Hubs;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<NotificationService>();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddSignalR();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.MapHub<NotificationHub>("/hubs/notifications");

await Seed(app);

app.Run();

static async Task Seed(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var role in new[] { "Student", "Teacher", "Admin" })
    {
        if (!await roles.RoleExistsAsync(role))
            await roles.CreateAsync(new IdentityRole(role));
    }

    await AddUser(users, "student@pucit.edu.pk", "Mudassir Ashraf", "BSEF24M015", "Student");
    await AddUser(users, "teacher@pucit.edu.pk", "Teacher", "", "Teacher");
    await AddUser(users, "admin@pucit.edu.pk", "Admin", "", "Admin");

    var teacher = await users.FindByEmailAsync("teacher@pucit.edu.pk");
    var student = await users.FindByEmailAsync("student@pucit.edu.pk");
    if (teacher == null || student == null)
        return;

    if (!db.CourseClasses.Any())
    {
        var web = new CourseClass
        {
            Title = "Web Engineering",
            InviteCode = "WEB2026",
            TeacherId = teacher.Id,
            CreatedAt = DateTime.UtcNow
        };
        var se = new CourseClass
        {
            Title = "Software Engineering",
            InviteCode = "SE2026",
            TeacherId = teacher.Id,
            CreatedAt = DateTime.UtcNow
        };
        var dbClass = new CourseClass
        {
            Title = "Database Systems",
            InviteCode = "DB2026",
            TeacherId = teacher.Id,
            CreatedAt = DateTime.UtcNow
        };

        db.CourseClasses.AddRange(web, se, dbClass);
        await db.SaveChangesAsync();

        db.Enrollments.Add(new Enrollment
        {
            CourseClassId = web.Id,
            StudentId = student.Id,
            JoinedAt = DateTime.UtcNow
        });
        db.Enrollments.Add(new Enrollment
        {
            CourseClassId = se.Id,
            StudentId = student.Id,
            JoinedAt = DateTime.UtcNow
        });

        db.Announcements.Add(new Announcement
        {
            CourseClassId = web.Id,
            AuthorId = teacher.Id,
            Title = "Lab 1 brief posted",
            Body = "Check the materials folder for Lab 1 setup steps.",
            CreatedAt = DateTime.UtcNow
        });

        db.WikiPosts.Add(new WikiPost
        {
            Title = "How to set up Expo for labs",
            Body = "Install Node, then create an Expo app with npx create-expo-app.",
            AuthorId = student.Id,
            Status = WikiStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });

        db.AppNotifications.Add(new AppNotification
        {
            UserId = student.Id,
            Message = "Welcome to PUCITians. Join classes with an invite code.",
            Link = "/Student",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
    }
}

static async Task AddUser(UserManager<ApplicationUser> users, string email, string name, string roll, string role)
{
    if (await users.FindByEmailAsync(email) != null)
        return;

    var user = new ApplicationUser
    {
        UserName = email,
        Email = email,
        EmailConfirmed = true,
        FullName = name,
        RollNumber = roll
    };

    var result = await users.CreateAsync(user, "Password@123");
    if (!result.Succeeded)
        throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

    await users.AddToRoleAsync(user, role);
}
