using Microsoft.AspNetCore.Http;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class FileUpload
    {
        public IFormFile File { get; set; }
        public string Type { get; set; }
    }
}
