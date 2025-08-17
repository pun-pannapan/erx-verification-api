using Erx.Verification.Domain.Enums;
using System.IO;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class MatiVerificationContent
    {
        public Stream Stream { get; set; }
        public FileType FileType { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string CountryCode { get; set; }
    }
}
