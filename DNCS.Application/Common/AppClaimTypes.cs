namespace DNCS.Application.Common;

// One place for custom claim names, so the code that writes the claim (Infrastructure)
// and the code that reads it (Web) can never drift apart through a typo.
public static class AppClaimTypes
{
    public const string EmployeeId = "EmployeeID";
}
