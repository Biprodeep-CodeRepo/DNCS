using DNCS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Interfaces.Repositories;

public interface IEmployeeRepository : IGenericRepository<Employee>
{
    Task<Employee?> GetByEmployeeCodeAsync(string EmployeeCode);
}
