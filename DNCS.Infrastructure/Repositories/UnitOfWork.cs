using DNCS.Application.Interfaces.Repositories;
using DNCS.Infrastructure.Persistence;

namespace DNCS.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    public  INoteRepository Notes { get; }
    public  IEmployeeRepository Employees { get; }
    private readonly ApplicationDbContext _context;
    public UnitOfWork(ApplicationDbContext context , IEmployeeRepository employeeRepository , INoteRepository noteRepository)
    {
        _context = context;
        Notes = noteRepository;
        Employees = employeeRepository;
    }
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
