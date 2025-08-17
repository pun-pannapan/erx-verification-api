using System;

namespace Erx.Verification.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ExcelExportAttribute : Attribute
    {
        public string TableName { get; set; }
        public ExcelExportAttribute(string tableName)
        {
            TableName = tableName;
        }
    }
}
