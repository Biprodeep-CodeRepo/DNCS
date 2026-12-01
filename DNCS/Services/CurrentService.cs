using DNCS.Application.Common;
using DNCS.Application.Interfaces;

namespace DNCS.WEB.Services;

public class CurrentService : ICurrentService
{
    private readonly IHttpContextAccessor httpContextAccessor;

    public CurrentService(IHttpContextAccessor httpContextAccessor)
    {
        this.httpContextAccessor = httpContextAccessor;
    }

    public Guid GetEmployeeId()
    {
        var employeeIdClaim = httpContextAccessor.HttpContext?.User.FindFirst(AppClaimTypes.EmployeeId)?.Value;

        // TryParse instead of Parse: a bad claim gives a clear error, not a FormatException.
        if (!Guid.TryParse(employeeIdClaim, out var employeeId))
        {
            throw new UnauthorizedAccessException("This login is not linked to an employee record.");
        }

        return employeeId;
    }
}
