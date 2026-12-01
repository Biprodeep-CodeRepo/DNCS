using DNCS.Application.Interfaces.Repositories;
using DNCS.Domain.Entities;
using DNCS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DNCS.Infrastructure.Repositories;

public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(ApplicationDbContext context) : base(context)
    {

    }
    public async Task<Employee?> GetByEmployeeCodeAsync(string EmployeeCode)
    {
        return await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeCode == EmployeeCode); 
    }
}
