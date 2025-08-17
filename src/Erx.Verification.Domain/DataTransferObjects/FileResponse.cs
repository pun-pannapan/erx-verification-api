using System;
using System.Collections.Generic;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class FileResponse
    {
        public string AbsoluteUri { get; set; }
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string FileDisplayName { get; set; }
        public string Type { get; set; }
        public DateTime LastModifiedDateTime { get; set; }
        public IDictionary<string, string> MetaData { get; set; }
    }
}
