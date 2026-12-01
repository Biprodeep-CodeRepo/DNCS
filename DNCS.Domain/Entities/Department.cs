using DNCS.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Domain.Entities;

public class Department : BaseEntity
{
    public string? Name { get; private set; }

    protected Department() { }
    public Department(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }
}
