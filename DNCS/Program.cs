using DNCS.Application;
using DNCS.Application.Interfaces;
using DNCS.Application.POCO.Models;
using DNCS.Infrastructure;
using DNCS.Infrastructure.Identity;
using DNCS.WEB.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // Every page requires login unless marked [AllowAnonymous].
    options.Filters.Add(new AuthorizeFilter());

    // FIX: every POST/PUT/DELETE must carry a valid anti-forgery token (CSRF protection).
    // Before, only Login checked it; Notes/Create accepted forged requests.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// FIX: was configured twice; the second call silently merged into the first. One place now.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
    options.SlidingExpiration = true;
});

var adminSettings = builder.Configuration.GetSection("AdminUserSettings").Get<AdminUserSettings>();

builder.Services.AddApplication()
                .AddInfrastructure(builder.Configuration);

// FIX: RequireRole("Approver,Admin") looked for ONE role literally named "Approver,Admin".
// RequireRole takes separate arguments. Also "Creator" was never seeded -- use "Employee".
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanApprove", policy => policy.RequireRole("Approver", "Admin"))
    .AddPolicy("CanCreate", policy => policy.RequireRole("Employee", "Admin"));

builder.Services.AddHttpContextAccessor();   // CurrentService depends on this; register it explicitly
builder.Services.AddScoped<ICurrentService, CurrentService>();

var app = builder.Build();

// Apply migrations + seed roles/admin. See IdentitySeeder for details.
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider, adminSettings);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// FIX: redirect to HTTPS *before* serving anything, including static files.
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await app.RunAsync();
