using System;
using System.Collections.Generic;
using System.IO;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class Blob
    {
        public string FileName { get; set; }
        public string FileDisplayName { get; set; }
        public string ContentType { get; set; }
        public Stream Stream { get; set; }
        public DateTime UploadedDateTime { get; set; }
        public IDictionary<string, string> Tags { get; set; }
    }
}
