using DNCS.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Domain.Entities;

public class Employee : BaseEntity
{
    public string EmployeeCode { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public Department Department { get; private set; } = null!;
    public Designation Designation { get; private set; } = null!;
    public Employee? Manager { get; private set; }

    protected Employee() { }

    public Employee(string employeecode , string fullname , Department dept , Designation desig , Employee? mngr = null)
    {
        EmployeeCode = employeecode ?? throw new ArgumentNullException(nameof(employeecode));
        FullName = fullname ?? throw new ArgumentNullException(nameof(fullname));
        Department = dept ?? throw new ArgumentNullException(nameof(dept));
        Designation = desig ?? throw new ArgumentNullException(nameof(desig));
        Manager = mngr;
    }
}
