using System;
using System.Collections.Generic;

namespace Erx.Verification.Domain.Exceptions
{
    public abstract class ExceptionBase : Exception
    {
        protected ExceptionBase() : this(null) { }
        protected ExceptionBase(string message) : base(message) { }
        public IEnumerable<string> Details { get; set; }
    }
}
