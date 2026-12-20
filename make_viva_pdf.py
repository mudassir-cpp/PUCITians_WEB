"""Generate PUCITians viva study PDF."""
from pathlib import Path

from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY, TA_LEFT
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import cm, mm
from reportlab.platypus import (
    KeepTogether,
    ListFlowable,
    ListItem,
    PageBreak,
    Paragraph,
    Preformatted,
    SimpleDocTemplate,
    Spacer,
    Table,
    TableStyle,
)

OUT = Path(__file__).resolve().parent / "PUCITians_Viva_Study_Guide.pdf"

BLUE = colors.HexColor("#0d6efd")
DARK = colors.HexColor("#1a1a1a")
GRAY = colors.HexColor("#444444")
LIGHT = colors.HexColor("#f1f5f9")
CODE_BG = colors.HexColor("#1e293b")
CODE_FG = colors.HexColor("#f8fafc")
BORDER = colors.HexColor("#cbd5e1")


def styles():
    base = getSampleStyleSheet()
    s = {
        "cover_title": ParagraphStyle(
            "cover_title",
            parent=base["Title"],
            fontName="Helvetica-Bold",
            fontSize=22,
            textColor=BLUE,
            alignment=TA_CENTER,
            spaceAfter=8,
        ),
        "cover_sub": ParagraphStyle(
            "cover_sub",
            parent=base["Normal"],
            fontName="Helvetica",
            fontSize=12,
            textColor=GRAY,
            alignment=TA_CENTER,
            spaceAfter=4,
        ),
        "h1": ParagraphStyle(
            "h1",
            parent=base["Heading1"],
            fontName="Helvetica-Bold",
            fontSize=16,
            textColor=BLUE,
            spaceBefore=6,
            spaceAfter=8,
            borderPadding=3,
        ),
        "h2": ParagraphStyle(
            "h2",
            parent=base["Heading2"],
            fontName="Helvetica-Bold",
            fontSize=12.5,
            textColor=DARK,
            spaceBefore=10,
            spaceAfter=5,
        ),
        "h3": ParagraphStyle(
            "h3",
            parent=base["Heading3"],
            fontName="Helvetica-Bold",
            fontSize=11,
            textColor=colors.HexColor("#1e40af"),
            spaceBefore=8,
            spaceAfter=4,
        ),
        "body": ParagraphStyle(
            "body",
            parent=base["Normal"],
            fontName="Helvetica",
            fontSize=9.5,
            leading=13,
            textColor=DARK,
            alignment=TA_JUSTIFY,
            spaceAfter=5,
        ),
        "say": ParagraphStyle(
            "say",
            parent=base["Normal"],
            fontName="Helvetica-Oblique",
            fontSize=9.5,
            leading=13,
            textColor=colors.HexColor("#0f766e"),
            leftIndent=8,
            rightIndent=8,
            spaceBefore=4,
            spaceAfter=8,
            backColor=colors.HexColor("#ecfdf5"),
            borderPadding=6,
        ),
        "bullet": ParagraphStyle(
            "bullet",
            parent=base["Normal"],
            fontName="Helvetica",
            fontSize=9.5,
            leading=12.5,
            textColor=DARK,
            leftIndent=4,
        ),
        "code": ParagraphStyle(
            "code",
            fontName="Courier",
            fontSize=8.0,
            leading=10.2,
            textColor=CODE_FG,
            backColor=CODE_BG,
            leftIndent=6,
            rightIndent=6,
            spaceBefore=4,
            spaceAfter=8,
        ),
        "caption": ParagraphStyle(
            "caption",
            parent=base["Normal"],
            fontName="Helvetica-Oblique",
            fontSize=8.5,
            textColor=GRAY,
            spaceAfter=3,
        ),
        "meta": ParagraphStyle(
            "meta",
            parent=base["Normal"],
            fontName="Helvetica",
            fontSize=9.5,
            textColor=GRAY,
            alignment=TA_CENTER,
            spaceAfter=2,
        ),
        "footer": ParagraphStyle(
            "footer",
            parent=base["Normal"],
            fontName="Helvetica",
            fontSize=8,
            textColor=GRAY,
            alignment=TA_CENTER,
        ),
        "th": ParagraphStyle(
            "th",
            parent=base["Normal"],
            fontName="Helvetica-Bold",
            fontSize=8.5,
            textColor=DARK,
            leading=11,
        ),
        "td": ParagraphStyle(
            "td",
            parent=base["Normal"],
            fontName="Helvetica",
            fontSize=8.5,
            textColor=DARK,
            leading=11,
        ),
    }
    return s


def P(text, style):
    return Paragraph(text, style)


def bullets(items, style):
    return ListFlowable(
        [ListItem(Paragraph(i, style), leftIndent=12, bulletColor=BLUE) for i in items],
        bulletType="bullet",
        start="•",
        leftIndent=15,
        bulletFontSize=9,
    )


def code_block(src: str, st):
    # Keep code readable; trim trailing blank lines
    text = src.strip("\n")
    return Preformatted(text, st["code"], maxLineLength=110)


def table(headers, rows, col_widths, st):
    data = [[P(f"<b>{h}</b>", st["th"]) for h in headers]]
    for row in rows:
        data.append([P(cell, st["td"]) for cell in row])
    t = Table(data, colWidths=col_widths, repeatRows=1)
    t.setStyle(
        TableStyle(
            [
                ("BACKGROUND", (0, 0), (-1, 0), colors.HexColor("#dbeafe")),
                ("GRID", (0, 0), (-1, -1), 0.4, BORDER),
                ("VALIGN", (0, 0), (-1, -1), "TOP"),
                ("LEFTPADDING", (0, 0), (-1, -1), 5),
                ("RIGHTPADDING", (0, 0), (-1, -1), 5),
                ("TOPPADDING", (0, 0), (-1, -1), 4),
                ("BOTTOMPADDING", (0, 0), (-1, -1), 4),
                ("ROWBACKGROUNDS", (0, 1), (-1, -1), [colors.white, LIGHT]),
            ]
        )
    )
    return t


def add_page_number(canvas, doc):
    canvas.saveState()
    canvas.setFont("Helvetica", 8)
    canvas.setFillColor(GRAY)
    canvas.drawCentredString(
        A4[0] / 2,
        12 * mm,
        f"PUCITians Viva Guide — Mudassir Ashraf (BSEF24M015) — page {doc.page}",
    )
    canvas.setStrokeColor(BORDER)
    canvas.line(18 * mm, 16 * mm, A4[0] - 18 * mm, 16 * mm)
    canvas.restoreState()


def build():
    st = styles()
    story = []
    W = A4[0] - 36 * mm  # usable width roughly

    # ---- COVER ----
    story.append(Spacer(1, 2.2 * cm))
    story.append(P("PUCITians", st["cover_title"]))
    story.append(P("Web Engineering — Viva Study Guide", st["cover_sub"]))
    story.append(Spacer(1, 6))
    story.append(P("Deep explanation of every deliverable, commit, and key code", st["meta"]))
    story.append(Spacer(1, 18))
    story.append(
        table(
            ["Field", "Value"],
            [
                ["Student", "Mudassir Ashraf"],
                ["Roll No", "BSEF24M015"],
                ["Course", "Web Engineering — Semester Project"],
                ["Repo", "PUCITians_WEB"],
                ["Domain (planned)", "pucit.app"],
            ],
            [4.5 * cm, 11.5 * cm],
            st,
        )
    )
    story.append(Spacer(1, 16))
    story.append(P("<b>Commits = Deliverables</b>", st["h2"]))
    story.append(
        table(
            ["Commit", "Date", "Message", "Deliverable"],
            [
                ["e4b8449", "10 Nov 2026", "Deliverable 1", "D1 — Static HTML"],
                ["8116e8a", "17 Nov 2026", "D2 Submission", "D2 — MVC + Identity"],
                ["2d3d12f", "25 Nov 2026", "D3 Submission", "D3 — IIS deploy"],
                ["8abf7a6", "3 Dec 2026", "dec 3,2026 D4", "D4 — Domain features"],
            ],
            [2.6 * cm, 2.8 * cm, 4.2 * cm, 6.4 * cm],
            st,
        )
    )
    story.append(Spacer(1, 14))
    story.append(
        P(
            "<b>One-line pitch:</b> PUCITians is a campus academic hub where students, teachers, "
            "and admins manage classes, announcements, and a moderated wiki in one place, "
            "with role-based login restricted to @pucit.edu.pk.",
            st["body"],
        )
    )
    story.append(
        P(
            "Demo passwords (all three roles): <b>Password@123</b> — "
            "student@pucit.edu.pk / teacher@pucit.edu.pk / admin@pucit.edu.pk",
            st["body"],
        )
    )

    # ---- PRODUCT ----
    story.append(PageBreak())
    story.append(P("1. Product &amp; Problem", st["h1"]))
    story.append(
        P(
            "<b>Problem:</b> At PUCIT, lecture slides live on print servers, TA marksheets sit in "
            "scattered Google Docs, past papers live in senior GitHub repos, and announcements are "
            "buried in chats. Students waste time searching and miss updates.",
            st["body"],
        )
    )
    story.append(
        P(
            "<b>Solution:</b> One web app (planned host pucit.app) that centralizes classes, "
            "materials/announcements, privacy-aware marks, and a student wiki moderated by admins.",
            st["body"],
        )
    )
    story.append(P("Roles", st["h2"]))
    story.append(
        bullets(
            [
                "<b>Admin</b> — create classes, assign teachers, approve/reject wiki, manage users.",
                "<b>Teacher / TA</b> — post announcements/materials, manage marksheet visibility.",
                "<b>Student</b> — join via invite code, view materials/allowed marks, submit wiki drafts.",
            ],
            st["bullet"],
        )
    )
    story.append(P("How the four deliverables connect", st["h2"]))
    story.append(
        bullets(
            [
                "<b>D1</b> — Draw the screens (static HTML).",
                "<b>D2</b> — Make login and role pages real (ASP.NET Core MVC + Identity + SQLite).",
                "<b>D3</b> — Host that app on local IIS.",
                "<b>D4</b> — Wire real class / enrollment / announcement / wiki / notification logic.",
            ],
            st["bullet"],
        )
    )
    story.append(P("Repo layout (what lives where)", st["h2"]))
    story.append(
        code_block(
            """/
  index.html, login.html, signup.html          ← D1 static pages
  student-home.html, teacher-home.html, admin-home.html
  css/styles.css
  PUCITians_Web_Project_Description.html|.pdf
  D3/README.md + D3/screenshots/               ← D3 IIS evidence
  PUCITians_WEB/                               ← D2+D4 live MVC app
    Program.cs, Controllers/, Models/, Data/, Views/, Hubs/, Repositories/, Services/""",
            st,
        )
    )

    # ---- D1 ----
    story.append(PageBreak())
    story.append(P("2. D1 — Static HTML Prototype (commit e4b8449)", st["h1"]))
    story.append(
        P(
            "D1 has <b>no server, no database, no C#</b>. It is a Bootstrap frontend mock so the "
            "product idea and page flow are visible. Open files directly in a browser.",
            st["body"],
        )
    )
    story.append(P("Files added", st["h2"]))
    story.append(
        table(
            ["File", "Purpose"],
            [
                ["index.html", "Landing page + feature list + links to role pages"],
                ["login.html", "Fake login form (no real auth)"],
                ["signup.html", "Fake signup form"],
                ["student-home.html / teacher-home.html / admin-home.html", "Role dashboard look"],
                ["css/styles.css", "Shared look (cards, spacing)"],
                ["Project description HTML/PDF", "Problem &amp; solution write-up"],
            ],
            [6.5 * cm, 9.5 * cm],
            st,
        )
    )
    story.append(P("How fake login works (code idea)", st["h2"]))
    story.append(
        P(
            "The form does not check a password. A role &lt;select&gt; changes the form action with "
            "JavaScript, so submit just navigates to that HTML page.",
            st["body"],
        )
    )
    story.append(P("login.html — role redirect (simplified)", st["caption"]))
    story.append(
        code_block(
            """<form action="student-home.html">
  <input type="email" placeholder="name@pucit.edu.pk">
  <input type="password">
  <select id="role" onchange="goRole()">
    <option value="student-home.html">Student</option>
    <option value="teacher-home.html">Teacher / TA</option>
    <option value="admin-home.html">Admin</option>
  </select>
  <button type="submit">Login</button>
</form>
<script>
function goRole() {
  document.querySelector('form').action = document.getElementById('role').value;
}
</script>""",
            st,
        )
    )
    story.append(
        P(
            "Say in viva: “In D1 I designed the UI: home, login, signup, and three role homes. "
            "Forms are not authenticated — they only link to static pages so the flow is visible.”",
            st["say"],
        )
    )

    # ---- D2 ----
    story.append(PageBreak())
    story.append(P("3. D2 — ASP.NET Core MVC + Identity (commit 8116e8a)", st["h1"]))
    story.append(
        P(
            "D2 turns the static idea into a <b>real web app</b> under folder <b>PUCITians_WEB/</b>. "
            "Stack: ASP.NET Core MVC on <b>.NET 10</b>, ASP.NET Identity (users/roles/cookies), "
            "EF Core + <b>SQLite</b> (app.db), Bootstrap in wwwroot.",
            st["body"],
        )
    )
    story.append(P("MVC request flow", st["h2"]))
    story.append(
        code_block(
            """Browser  →  Controller action  →  Identity / DbContext  →  Razor View (.cshtml)  →  HTML""",
            st,
        )
    )
    story.append(P("Important files", st["h2"]))
    story.append(
        table(
            ["File", "Job"],
            [
                ["Program.cs", "Register DB, Identity, cookies, routing; seed roles + users"],
                ["AccountController.cs", "Login, Register, Logout + role redirect"],
                ["Student/Teacher/AdminController.cs", "Dashboards with [Authorize(Roles=...)]"],
                ["ApplicationUser.cs", "Extra fields: FullName, RollNumber"],
                ["ApplicationDbContext.cs", "EF Core context (Identity tables in D2)"],
                ["Views/Account/*.cshtml", "Real login/register pages"],
                ["Migrations/*", "CreateIdentitySchema + UserProfile"],
            ],
            [5.5 * cm, 10.5 * cm],
            st,
        )
    )

    story.append(P("Program.cs — Identity + SQLite (core idea)", st["h2"]))
    story.append(
        P(
            "Connection string points at SQLite. Identity is added with roles. Cookie LoginPath "
            "is /Account/Login so unauthorized users hit your custom pages, not default UI only.",
            st["body"],
        )
    )
    story.append(P("Simplified Program.cs setup", st["caption"]))
    story.append(
        code_block(
            """builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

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

// pipeline: UseAuthentication → UseAuthorization → MapControllerRoute
await Seed(app);  // migrate DB, create roles + demo users""",
            st,
        )
    )

    story.append(P("AccountController — login &amp; @pucit.edu.pk rule", st["h2"]))
    story.append(
        P(
            "Login uses SignInManager.PasswordSignInAsync. On success it finds the user, stores "
            "name/role in Session, and redirects by role. Register rejects emails that do not end "
            "with @pucit.edu.pk, creates ApplicationUser, Assigns role, then signs in.",
            st["body"],
        )
    )
    story.append(P("Login + Register (key lines)", st["caption"]))
    story.append(
        code_block(
            """// LOGIN
var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, false);
if (!result.Succeeded) { /* show error */ }
var user = await _userManager.FindByEmailAsync(model.Email);
await StoreSessionAsync(user);
return await RedirectToRole(user);

// REGISTER — PUCIT-only email
if (!model.Email.EndsWith("@pucit.edu.pk", StringComparison.OrdinalIgnoreCase))
{
    ModelState.AddModelError(nameof(model.Email), "Use your @pucit.edu.pk email.");
    return View(model);
}
var created = await _userManager.CreateAsync(user, model.Password);
await _userManager.AddToRoleAsync(user, model.Role);
await _signInManager.SignInAsync(user, false);

// ROLE REDIRECT
if (await _userManager.IsInRoleAsync(user, "Admin"))
    return RedirectToAction("Index", "Admin");
if (await _userManager.IsInRoleAsync(user, "Teacher"))
    return RedirectToAction("Index", "Teacher");
return RedirectToAction("Index", "Student");""",
            st,
        )
    )

    story.append(P("Role protection on controllers", st["h2"]))
    story.append(
        code_block(
            """[Authorize(Roles = "Student")]
public class StudentController : Controller { ... }

[Authorize(Roles = "Teacher")]
public class TeacherController : Controller { ... }

[Authorize(Roles = "Admin")]
public class AdminController : Controller { ... }""",
            st,
        )
    )
    story.append(
        P(
            "Wrong role → authorization fails → redirected to login / access denied path. "
            "This is how D2 enforces separation of dashboards.",
            st["body"],
        )
    )

    story.append(P("Seeded demo users (Program.cs Seed)", st["h2"]))
    story.append(
        table(
            ["Email", "Role", "Password"],
            [
                ["student@pucit.edu.pk", "Student (Mudassir / BSEF24M015)", "Password@123"],
                ["teacher@pucit.edu.pk", "Teacher", "Password@123"],
                ["admin@pucit.edu.pk", "Admin", "Password@123"],
            ],
            [5.5 * cm, 6.5 * cm, 4 * cm],
            st,
        )
    )
    story.append(
        P(
            "<b>Honest D2 limit:</b> dashboards existed but data was mostly hardcoded. Buttons "
            "looked real; domain tables (Class, Wiki, Announcement) came in D4.",
            st["body"],
        )
    )
    story.append(
        P(
            "Say in viva: “D2 is the real app: MVC, Identity login with roles, EF Core SQLite. "
            "Signup limited to PUCIT emails. Role-based controllers protect each dashboard. "
            "At this stage dashboard data was still placeholder.”",
            st["say"],
        )
    )
    story.append(P("Run locally", st["h2"]))
    story.append(
        code_block(
            """cd C:\\Users\\mizi\\PUCITians_WEB\\PUCITians_WEB
dotnet run
# first run: Migrate() + Seed() create app.db and demo users""",
            st,
        )
    )

    # ---- D3 ----
    story.append(PageBreak())
    story.append(P("4. D3 — IIS Deployment (commit 2d3d12f)", st["h1"]))
    story.append(
        P(
            "D3 is <b>not new app features</b>. Same D2 MVC app is published and hosted on "
            "<b>local IIS</b>. The git commit mainly adds D3/README.md, screenshots, and README "
            "updates as evidence.",
            st["body"],
        )
    )
    story.append(P("Your deployed settings", st["h2"]))
    story.append(
        table(
            ["Setting", "Value"],
            [
                ["Publish folder", "C:\\Publish\\PUCITians"],
                ["Site / App Pool name", "PUCITians"],
                ["Port / URL", "8085 → http://localhost:8085"],
                [".NET CLR (app pool)", "No Managed Code"],
                ["Pipeline", "Integrated"],
                ["Identity", "ApplicationPoolIdentity"],
                ["Load User Profile", "True"],
                ["ACL", "IIS_IUSRS + IIS APPPOOL\\PUCITians → Modify"],
                ["Evidence", "D3/screenshots/*.png"],
            ],
            [5 * cm, 11 * cm],
            st,
        )
    )

    story.append(P("Why “No Managed Code”?", st["h2"]))
    story.append(
        P(
            "ASP.NET Core does not run inside the old .NET Framework CLR inside IIS. IIS uses the "
            "<b>ASP.NET Core Module (ANCM)</b> from the Hosting Bundle to start your published "
            "app (Kestrel behind IIS). So the pool is No Managed Code.",
            st["body"],
        )
    )

    story.append(P("REDO IIS FROM SCRATCH (if sir asks)", st["h2"]))
    story.append(P("Step 0 — Prerequisites", st["h3"]))
    story.append(
        bullets(
            [
                "Install IIS: Web Server + Management Console (Windows Features / DISM).",
                "Install <b>ASP.NET Core Hosting Bundle</b> matching the app (.NET 10.x).",
                "Restart IIS after Hosting Bundle: <font face='Courier'>net stop was /y</font> then "
                "<font face='Courier'>net start w3svc</font> (elevated), or reboot once.",
            ],
            st["bullet"],
        )
    )
    story.append(P("Step 1 — Publish", st["h3"]))
    story.append(
        code_block(
            """cd C:\\Users\\mizi\\PUCITians_WEB\\PUCITians_WEB
dotnet publish -c Release -o C:\\Publish\\PUCITians
# folder must contain PUCITians_WEB.dll, web.config, wwwroot, etc.""",
            st,
        )
    )
    story.append(P("Step 2 — App pool (IIS Manager)", st["h3"]))
    story.append(
        bullets(
            [
                "Application Pools → Add Application Pool → name <b>PUCITians</b>.",
                ".NET CLR version: <b>No Managed Code</b>; Pipeline: Integrated.",
                "Advanced Settings: Identity = ApplicationPoolIdentity; Load User Profile = True.",
            ],
            st["bullet"],
        )
    )
    story.append(P("Step 3 — Website", st["h3"]))
    story.append(
        bullets(
            [
                "Sites → Add Website → name <b>PUCITians</b>, pool <b>PUCITians</b>.",
                "Physical path: <b>C:\\Publish\\PUCITians</b>.",
                "Binding: http, All Unassigned, port <b>8085</b>, empty host name.",
            ],
            st["bullet"],
        )
    )
    story.append(P("Step 4 — Folder permissions", st["h3"]))
    story.append(
        bullets(
            [
                "On C:\\Publish\\PUCITians → Security → Add:",
                "<b>IIS_IUSRS</b> → Modify",
                "<b>IIS APPPOOL\\PUCITians</b> → Modify (needed to read files and write SQLite app.db)",
            ],
            st["bullet"],
        )
    )
    story.append(P("Step 5 — Verify", st["h3"]))
    story.append(
        bullets(
            [
                "Open http://localhost:8085",
                "Login student / teacher / admin with Password@123 and confirm redirects.",
                "Screenshots: IIS sites, app pools, home, login, three dashboards, publish folder.",
            ],
            st["bullet"],
        )
    )
    story.append(P("If it breaks — quick fixes", st["h2"]))
    story.append(
        table(
            ["Symptom", "Likely fix"],
            [
                ["500.19 / ANCM missing", "Reinstall Hosting Bundle; restart WAS/W3SVC"],
                ["500.30 startup failure", "Event Viewer; check DB path &amp; permissions"],
                ["SQLite cannot write", "Give Modify on publish folder to app pool identity"],
                ["Port already used", "Change binding or stop other site on 8085"],
                ["Old code still showing", "Re-publish; Recycle app pool"],
            ],
            [5.5 * cm, 10.5 * cm],
            st,
        )
    )
    story.append(
        P(
            "Say in viva: “D3 is deployment. I published with dotnet publish to C:\\Publish\\PUCITians, "
            "created an IIS site and No Managed Code pool on port 8085, gave the pool Modify rights, "
            "and verified all three logins. Screenshots are in D3/screenshots.”",
            st["say"],
        )
    )

    # ---- D4 ----
    story.append(PageBreak())
    story.append(P("5. D4 — Domain Features (commit 8abf7a6)", st["h1"]))
    story.append(
        P(
            "D4 keeps the same MVC + Identity app but makes dashboards <b>real</b>: domain models, "
            "repository pattern, memory cache, session, SignalR notifications, and working POST actions.",
            st["body"],
        )
    )
    story.append(P("New entities (ApplicationDbContext)", st["h2"]))
    story.append(
        table(
            ["Model", "Meaning"],
            [
                ["CourseClass", "Class with unique InviteCode + TeacherId"],
                ["Enrollment", "Student ↔ class link (unique pair)"],
                ["Announcement", "Teacher post inside a class"],
                ["WikiPost", "Student draft; Pending / Approved / Rejected"],
                ["AppNotification", "Per-user in-app notification"],
            ],
            [4 * cm, 12 * cm],
            st,
        )
    )
    story.append(P("DbContext excerpt", st["caption"]))
    story.append(
        code_block(
            """public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<CourseClass> CourseClasses => Set<CourseClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<WikiPost> WikiPosts => Set<WikiPost>();
    public DbSet<AppNotification> AppNotifications => Set<AppNotification>();
    // OnModelCreating: unique InviteCode, unique (CourseClassId, StudentId), FKs...
}""",
            st,
        )
    )

    story.append(P("Repository pattern", st["h2"]))
    story.append(
        P(
            "Controllers depend on <b>IRepository&lt;T&gt;</b> instead of talking to DbContext for "
            "every query. Generic Repository wraps EF Core CRUD. Registered in Program.cs as scoped.",
            st["body"],
        )
    )
    story.append(
        code_block(
            """public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}

// Program.cs
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));""",
            st,
        )
    )

    story.append(P("What each role can do (real actions)", st["h2"]))
    story.append(
        table(
            ["Role", "Action", "Controller method"],
            [
                ["Student", "Join class by invite code", "Join(inviteCode)"],
                ["Student", "Submit wiki draft (Pending)", "SubmitWiki(...)"],
                ["Teacher", "Post announcement + notify students", "Announce(...)"],
                ["Admin", "Create class + invite code", "CreateClass(...)"],
                ["Admin", "Approve / reject wiki + notify author", "ApproveWiki / RejectWiki"],
            ],
            [2.8 * cm, 7.2 * cm, 6 * cm],
            st,
        )
    )

    story.append(P("Student — join class (code idea)", st["h2"]))
    story.append(
        code_block(
            """[HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Join(string inviteCode)
{
    inviteCode = (inviteCode ?? "").Trim().ToUpperInvariant();
    HttpContext.Session.SetString("LastInviteCode", inviteCode);

    var course = (await _classes.FindAsync(c => c.InviteCode == inviteCode)).FirstOrDefault();
    if (course == null) { TempData["Error"] = "No class found..."; return RedirectToAction(nameof(Index)); }

    // prevent duplicate enrollment, then:
    await _enrollments.AddAsync(new Enrollment {
        CourseClassId = course.Id, StudentId = user.Id, JoinedAt = DateTime.UtcNow
    });
    await _enrollments.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
}""",
            st,
        )
    )

    story.append(P("Teacher — announce + notify", st["h2"]))
    story.append(
        P(
            "Teacher posts to a class they own. Then NotificationService notifies every enrolled "
            "student: save AppNotification in DB and push live via SignalR.",
            st["body"],
        )
    )
    story.append(
        code_block(
            """await _announcements.AddAsync(new Announcement {
    CourseClassId = course.Id, AuthorId = user.Id,
    Title = announcementTitle.Trim(), Body = announcementBody.Trim(),
    CreatedAt = DateTime.UtcNow
});
await _announcements.SaveChangesAsync();

var enrollments = await _enrollments.FindAsync(e => e.CourseClassId == course.Id);
await _notifications.NotifyManyAsync(
    enrollments.Select(e => e.StudentId),
    $"New announcement in {course.Title}: {announcementTitle.Trim()}",
    "/Student");""",
            st,
        )
    )

    story.append(P("Admin — create class &amp; review wiki", st["h2"]))
    story.append(
        bullets(
            [
                "<b>CreateClass</b> finds teacher by email, generates invite like WEB1234 from title + random digits, clears class cache.",
                "<b>ApproveWiki / RejectWiki</b> set WikiStatus, ReviewedAt, clear pending-wiki cache, NotifyAsync author.",
            ],
            st["bullet"],
        )
    )
    story.append(
        code_block(
            """// Invite code helper
var prefix = new string(title.Where(char.IsLetterOrDigit).Take(3).ToArray()).ToUpperInvariant();
return $"{prefix}{Random.Shared.Next(1000, 9999)}";  // e.g. WEB4821

// After wiki review
await _notifications.NotifyAsync(post.AuthorId,
    $"Your wiki post \"{post.Title}\" was {verb}.", "/Student");""",
            st,
        )
    )

    story.append(PageBreak())
    story.append(P("SignalR notifications (D4)", st["h2"]))
    story.append(
        P(
            "Hub path: <b>/hubs/notifications</b>. On connect, user is added to a SignalR group "
            "named by their user id. NotificationService saves to DB then SendAsync to that group. "
            "wwwroot/js/notifications.js listens for ReceiveNotification and updates the bell UI.",
            st["body"],
        )
    )
    story.append(P("NotificationHub + client JS (idea)", st["caption"]))
    story.append(
        code_block(
            """[Authorize]
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier;
        if (!string.IsNullOrEmpty(userId))
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        await base.OnConnectedAsync();
    }
}

// NotificationService
await notifications.AddAsync(notification);
await notifications.SaveChangesAsync();
await hub.Clients.Group(userId).SendAsync("ReceiveNotification", new { id, message, link, createdAt });

// notifications.js
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/notifications").withAutomaticReconnect().build();
connection.on("ReceiveNotification", function (payload) { /* prepend to bell list */ });
connection.start();""",
            st,
        )
    )

    story.append(P("Cache + Session (also D4)", st["h2"]))
    story.append(
        bullets(
            [
                "<b>IMemoryCache</b> — caches all classes (~5 min) and pending wiki (~2 min); cleared on create/approve.",
                "<b>Session</b> — stores FullName, Role after login; LastInviteCode after Join attempt.",
                "Registered in Program.cs: AddMemoryCache, AddSession, UseSession before auth.",
            ],
            st["bullet"],
        )
    )

    story.append(P("Seeded domain data (first empty DB)", st["h2"]))
    story.append(
        bullets(
            [
                "Classes: Web Engineering (WEB2026), Software Engineering (SE2026), Database Systems (DB2026).",
                "Student enrolled in Web + SE; sample announcement; pending wiki; welcome notification.",
            ],
            st["bullet"],
        )
    )
    story.append(
        P(
            "<b>Still not built (be honest):</b> Google OAuth, marksheets, Drive/GitHub resource hub / file uploads.",
            st["body"],
        )
    )
    story.append(
        P(
            "Say in viva: “D4 wired product logic: classes and invite codes, enrollments, announcements, "
            "moderated wiki, repository pattern, caching, session, and SignalR notifications.”",
            st["say"],
        )
    )

    # ---- DEMO + Q&A ----
    story.append(PageBreak())
    story.append(P("6. Viva Demo Script (2–3 minutes)", st["h1"]))
    story.append(
        bullets(
            [
                "Run <font face='Courier'>dotnet run</font> or open http://localhost:8085.",
                "Login <b>admin@pucit.edu.pk</b> / Password@123 → Create a class → note invite code.",
                "Logout → login <b>student@pucit.edu.pk</b> → Join with that code → Submit a wiki draft.",
                "Back as admin → Approve wiki (student should get a notification).",
                "Login <b>teacher@pucit.edu.pk</b> → Post announcement → student bell updates.",
            ],
            st["bullet"],
        )
    )

    story.append(P("7. Likely Questions — Short Answers", st["h1"]))
    story.append(
        table(
            ["Question", "Answer"],
            [
                [
                    "What is MVC?",
                    "Controller handles request; Model holds data; View (.cshtml) renders HTML. Route: {controller}/{action}/{id}.",
                ],
                [
                    "How does auth work?",
                    "ASP.NET Identity stores hashed passwords; cookie sign-in; [Authorize(Roles)] protects dashboards.",
                ],
                [
                    "Why SQLite?",
                    "Simple local DB for a student project; no SQL Server/LocalDB setup. File: app.db.",
                ],
                [
                    "D1 vs D2?",
                    "D1 static HTML only; D2 server-rendered MVC with real login and roles.",
                ],
                [
                    "D3 vs D4?",
                    "D3 = host on IIS; D4 = real classes/wiki/announcements/notifications in DB.",
                ],
                [
                    "What is Repository?",
                    "IRepository&lt;T&gt; wraps EF CRUD so controllers stay cleaner and testable.",
                ],
                [
                    "What is SignalR?",
                    "Real-time push: server sends ReceiveNotification to the user’s group; JS updates the bell.",
                ],
                [
                    "Why No Managed Code pool?",
                    "ASP.NET Core uses ANCM + its own process; classic CLR is not used.",
                ],
            ],
            [4.2 * cm, 11.8 * cm],
            st,
        )
    )

    story.append(Spacer(1, 12))
    story.append(P("Quick cheat — passwords &amp; invites", st["h2"]))
    story.append(
        code_block(
            """Password for all: Password@123
student@pucit.edu.pk | teacher@pucit.edu.pk | admin@pucit.edu.pk
Seeded invite codes: WEB2026 | SE2026 | DB2026
Dev:  cd PUCITians_WEB\\PUCITians_WEB  &&  dotnet run
IIS:  http://localhost:8085   publish → C:\\Publish\\PUCITians""",
            st,
        )
    )
    story.append(
        P(
            "End of guide. If asked something not built (OAuth, marks, resource hub), say it is "
            "in the project brief and planned after D4 Identity/domain foundation.",
            st["body"],
        )
    )

    doc = SimpleDocTemplate(
        str(OUT),
        pagesize=A4,
        leftMargin=18 * mm,
        rightMargin=18 * mm,
        topMargin=16 * mm,
        bottomMargin=20 * mm,
        title="PUCITians Viva Study Guide",
        author="Mudassir Ashraf (BSEF24M015)",
    )
    doc.build(story, onFirstPage=add_page_number, onLaterPages=add_page_number)
    print(f"Wrote {OUT}")


if __name__ == "__main__":
    build()
