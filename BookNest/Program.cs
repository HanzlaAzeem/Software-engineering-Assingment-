using BookNest.Data;
using BookNest.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Services (dependency injection container) ---

// EF Core with SQLite. The connection string comes from appsettings.json,
// falling back to a local file so the app runs with zero configuration.
var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? "Data Source=booknest.db";
builder.Services.AddDbContext<BookNestContext>(options =>
    options.UseSqlite(connectionString));

// Application services holding the business rules.
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<LoanService>();

// Cookie-based authentication. Unauthenticated users are sent to the login page.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- Create and seed the database on startup ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookNestContext>();
    DbSeeder.Seed(db);
}

// --- HTTP request pipeline ---
if (!app.Environment.IsDevelopment())
{
    // Friendly error page in production; HSTS for security.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();
