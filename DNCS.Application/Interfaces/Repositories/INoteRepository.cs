using DNCS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Interfaces.Repositories;

public interface INoteRepository : IGenericRepository<Note>
{
    Task<Note?> GetWithDetailsAsync(Guid id);
    Task<IReadOnlyList<Note>> GetByCreatorsAsync(Guid EmployeeId);
}
