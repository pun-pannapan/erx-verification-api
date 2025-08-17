using Microsoft.AspNetCore.Http;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class ResetMatiFileContent
    {
        public IFormFile IdCardFrontFile { get; set; }
        public IFormFile IdCardBackFile { get; set; }
        public IFormFile VideoSelfieFile { get; set; }
        public IFormFile PasspordFile { get; set; }
    }
}
