using DNCS.Application.POCO.Models;
using DNCS.Domain.Entities;
using DNCS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DNCS.Infrastructure.Identity;

public static class IdentitySeeder
{
    /// <summary>
    /// Runs at startup. Applies pending migrations, creates roles, and creates an admin
    /// login that is LINKED to a real Employee row (without that, nobody can create notes).
    /// Safe to run every time: each step checks "does it already exist?" first.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services, AdminUserSettings? options)
    {
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(options.AdminPassword))
            throw new InvalidOperationException(
                "AdminUserSettings:AdminPassword is not configured. Set it in appsettings.Development.json or user-secrets.");

        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // 1. Make sure the database schema is up to date.
        await db.Database.MigrateAsync();

        // 2. Roles
        foreach (var role in options.Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 3. Master data the admin employee needs
        var department = await db.Departments.FirstOrDefaultAsync(d => d.Name == "Administration");
        if (department is null)
        {
            department = new Department("Administration");
            db.Departments.Add(department);
        }

        var designation = await db.Designations.FirstOrDefaultAsync(d => d.Title == "Administrator");
        if (designation is null)
        {
            designation = new Designation("Administrator", 1);
            db.Designations.Add(designation);
        }

        // 4. Admin employee record
        var adminEmployee = await db.Employees.FirstOrDefaultAsync(e => e.EmployeeCode == "ADM001");
        if (adminEmployee is null)
        {
            adminEmployee = new Employee("ADM001", "System Administrator", department, designation);
            db.Employees.Add(adminEmployee);
        }

        await db.SaveChangesAsync();

        // 5. Admin login, linked to the employee
        var adminUser = await userManager.FindByEmailAsync(options.AdminEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = options.AdminEmail,
                Email = options.AdminEmail,
                EmailConfirmed = true,
                EmployeeId = adminEmployee.Id
            };

            var result = await userManager.CreateAsync(adminUser, options.AdminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    "Could not create admin user: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        }
        else if (adminUser.EmployeeId is null)
        {
            adminUser.EmployeeId = adminEmployee.Id;
            await userManager.UpdateAsync(adminUser);
        }

        // FIX: previously only "Admin" was assigned. Give the admin both so they can use Notes too.
        foreach (var role in new[] { "Admin", "Employee" })
        {
            if (!await userManager.IsInRoleAsync(adminUser, role))
                await userManager.AddToRoleAsync(adminUser, role);
        }
    }
}
