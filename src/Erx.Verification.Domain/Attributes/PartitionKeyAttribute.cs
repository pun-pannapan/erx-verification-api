using System;

namespace Erx.Verification.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property, Inherited = true)]
    public class PartitionKeyAttribute : Attribute
    {
        public bool IsCaseSensitive { get; set; }

        public PartitionKeyAttribute(bool isCaseSensitive = false)
        {
            IsCaseSensitive = isCaseSensitive;
        }
    }
}
