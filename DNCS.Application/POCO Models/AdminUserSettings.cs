namespace DNCS.Application.POCO.Models;

public class AdminUserSettings
{
    public string AdminEmail { get; set; } = string.Empty;

    // FIX: password used to be hardcoded ("Admin@123") in IdentitySeeder.
    // Now it comes from configuration (appsettings.Development.json or user-secrets).
    public string AdminPassword { get; set; } = string.Empty;

    public string[] Roles { get; set; } = [];
}
