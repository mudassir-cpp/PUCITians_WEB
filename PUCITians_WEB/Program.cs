using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PUCITians_WEB.Data;
using PUCITians_WEB.Hubs;
using PUCITians_WEB.Middleware;
using PUCITians_WEB.Models;
using PUCITians_WEB.Repositories;
using PUCITians_WEB.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
EnsureSqliteDirectory(connectionString);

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
    options.AccessDeniedPath = "/Home/Denied";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PucitCampus", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("Campus", "PUCIT"));
    options.AddPolicy("AdminPortal", policy =>
        policy.RequireRole("Admin").RequireClaim("Campus", "PUCIT"));
    options.AddPolicy("CanManageMarks", policy =>
        policy.RequireRole("Teacher").RequireClaim("Campus", "PUCIT"));
});

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<DapperQueryService>();
builder.Services.AddScoped<AutoEnrollService>();
builder.Services.AddScoped<ClassAccess>();
builder.Services.AddScoped<ActivityWriter>();
builder.Services.AddScoped<ClassBoardService>();
builder.Services.AddSingleton<ICampusClock, CampusClock>();
builder.Services.AddTransient<IInviteCodeService, InviteCodeService>();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();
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
app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseResponseCaching();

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

static void EnsureSqliteDirectory(string connectionString)
{
    var sqlite = new SqliteConnectionStringBuilder(connectionString);
    if (string.IsNullOrWhiteSpace(sqlite.DataSource) || sqlite.DataSource == ":memory:")
        return;

    var fullPath = Path.GetFullPath(sqlite.DataSource);
    var directory = Path.GetDirectoryName(fullPath);
    if (!string.IsNullOrWhiteSpace(directory))
        Directory.CreateDirectory(directory);
}

static async Task Seed(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    await CampusSeed.RunAsync(scope.ServiceProvider);
}
