using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Interfaces.Repositories;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<T>> ListAsync();
    Task AddAsync(T Entity);
    void Update(T Entity);
    void Delete(T Entity);
}
