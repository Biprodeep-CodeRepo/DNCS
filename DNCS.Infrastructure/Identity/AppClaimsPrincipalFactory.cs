using System.Security.Claims;
using DNCS.Application.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DNCS.Infrastructure.Identity;

/// <summary>
/// Identity calls this every time it builds the login cookie.
/// Adding the EmployeeID claim HERE (instead of in AccountController after sign-in) means:
///  - the claim is in the cookie from the very first request,
///  - nothing is written to the AspNetUserClaims table on every login,
///  - it is always the real Employee.Id, not the Identity user's Id.
/// </summary>
public class AppClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);   // keeps name, roles, etc.

        if (user.EmployeeId.HasValue)
        {
            identity.AddClaim(new Claim(AppClaimTypes.EmployeeId, user.EmployeeId.Value.ToString()));
        }

        return identity;
    }
}
