namespace DNCS.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    INoteRepository Notes { get; }
    IEmployeeRepository Employees { get; }
    Task<int> SaveChangesAsync();
}
