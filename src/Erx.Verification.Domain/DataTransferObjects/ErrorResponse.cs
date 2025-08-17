using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ErrorResponse
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public IEnumerable<string> Details { get; set; }
    }
}
