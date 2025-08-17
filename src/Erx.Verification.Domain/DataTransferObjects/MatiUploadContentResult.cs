using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class MatiUploadContentResult
    {
        public bool IsSucceeded { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public List<string> Details { get; set; }
    }
}
