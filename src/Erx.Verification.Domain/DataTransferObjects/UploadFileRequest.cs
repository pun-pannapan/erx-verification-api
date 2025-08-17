using System.Collections.Generic;
using System.IO;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class UploadFileRequest
    {
        public string InvestorId { get; set; }
        public string Filename { get; set; }
        public string ContentType { get; set; }
        public Stream Content { get; set; }
        public Dictionary<string, string> MetaData { get; set; }
    }
}
