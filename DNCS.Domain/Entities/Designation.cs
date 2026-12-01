using DNCS.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Domain.Entities;

public class Designation : BaseEntity
{
    public string? Title { get; private set; }
    public int HeirarchyLevel { get; private set; }

    protected Designation() { }
    public Designation(string title , int heirarchylevel)
    {
        if (heirarchylevel <= 0) throw new ArgumentException("Heirarchy Level must be positive");
        Title = title ??throw new ArgumentNullException(nameof(title));
        HeirarchyLevel = heirarchylevel;
    }
}
