using Microsoft.AspNetCore.Identity;

namespace DNCS.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    // FIX: was `int EmployeeID`, but Employee.Id is a Guid -- the two could never match.
    // Nullable because a login account may exist before it is linked to an employee record.
    public Guid? EmployeeId { get; set; }
}
