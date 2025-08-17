using System;

namespace Erx.Verification.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ExcelExportColumnAttribute : Attribute
    {
        public string ColumnName { get; set; }
        public int Ordinal { get; set; }
    }
}
