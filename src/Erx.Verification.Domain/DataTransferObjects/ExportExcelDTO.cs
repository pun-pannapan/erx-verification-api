using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ExportExcelDTO<T>
    {
        public Dictionary<string, string> Properties { get; set; }
        public List<T> Data { get; set; }
        public string SheetName { get; set; }
        public string SaveAsFileName { get; set; }
    }
}
