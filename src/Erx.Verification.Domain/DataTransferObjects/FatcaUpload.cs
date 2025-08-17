using Microsoft.AspNetCore.Http;

namespace Erx.Verification.Domain.DataTransferObjects
{
    public class FatcaUpload
    {
        public string NextState { get; set; }
        public IFormFile W8Ben { get; set; }
        public IFormFile W9 { get; set; }
        public IFormFile SurrenderCitizenship { get; set; }
        public bool IsUsCitizen { get; set; }
        public bool IsPermanentResident { get; set; }
        public bool IsUsTaxPayer { get; set; }
        public bool IsSurrenderedCitizenship { get; set; }
    }
}
