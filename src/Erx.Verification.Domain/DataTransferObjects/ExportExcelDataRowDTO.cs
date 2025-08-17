using System.Collections.Generic;
using System.Data;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ExportExcelDataRowDTO
    {
        public Dictionary<string, string> Properties { get; set; }
        public List<DataRow> Data { get; set; }
        public string TableName { get; set; }
        public string SheetName { get; set; }
        public string SaveAsFileName { get; set; }
    }
}
