using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Domain.Commons;

public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}